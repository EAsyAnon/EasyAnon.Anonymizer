// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using EasyAnon.Anonymizer.Domain.Exceptions;
using EasyAnon.Anonymizer.Domain.Interfaces;
using EasyAnon.Anonymizer.Domain.Models;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace EasyAnon.Anonymizer.Application.Services;

/// <summary>
/// Main service for anonymizing files.
/// </summary>
public class AnonymizationService : IAnonymizationService
{
    private readonly ILogger<AnonymizationService> _logger;
    private readonly IEnumerable<IFormatHandler> _formatHandlers;
    private readonly IFormatDetector _formatDetector;
    private readonly IAuditLogger _auditLogger;

    /// <summary>
    /// Initializes a new instance of the <see cref="AnonymizationService"/> class.
    /// </summary>
    public AnonymizationService(
        ILogger<AnonymizationService> logger,
        IEnumerable<IFormatHandler> formatHandlers,
        IFormatDetector formatDetector,
        IAuditLogger auditLogger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _formatHandlers = formatHandlers ?? throw new ArgumentNullException(nameof(formatHandlers));
        _formatDetector = formatDetector ?? throw new ArgumentNullException(nameof(formatDetector));
        _auditLogger = auditLogger ?? throw new ArgumentNullException(nameof(auditLogger));
    }

    /// <inheritdoc/>
    public async Task<AnonymizationResult> AnonymizeFileAsync(
        string filePath,
        AnonymizationOptions options,
        CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();
        var fileName = Path.GetFileName(filePath);

        using (_logger.BeginScope(new Dictionary<string, object>
        {
            ["FilePath"] = fileName,
            ["Operation"] = "Anonymization"
        }))
        {
            _logger.LogInformation("Starting anonymization for file: {FileName}", fileName);

            try
            {
                // Detect format
                var format = await DetectFormatAsync(filePath, cancellationToken);

                if (format == WsiFormat.Unknown)
                {
                    throw new UnsupportedFormatException(filePath);
                }

                // Find appropriate handler
                var handler = _formatHandlers.FirstOrDefault(h => h.SupportedFormat == format);

                if (handler == null)
                {
                    throw new UnsupportedFormatException(filePath);
                }

                // Perform anonymization
                var result = await handler.AnonymizeAsync(filePath, options, cancellationToken);

                stopwatch.Stop();

                // Log audit trail
                await LogAuditTrailAsync(result, options, stopwatch.ElapsedMilliseconds);

                _logger.LogInformation(
                    "Successfully anonymized file: {FileName}, Duration: {DurationMs}ms",
                    fileName,
                    stopwatch.ElapsedMilliseconds);

                return result;
            }
            catch (EasyAnonException ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "Anonymization failed for file: {FileName}", fileName);

                // Log failed audit trail
                await LogFailedAuditTrailAsync(filePath, options, ex, stopwatch.ElapsedMilliseconds);

                throw;
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "Unexpected error during anonymization: {FileName}", fileName);

                // Log failed audit trail
                await LogFailedAuditTrailAsync(filePath, options, ex, stopwatch.ElapsedMilliseconds);

                throw new AnonymizationException($"Unexpected error processing '{filePath}'", ex);
            }
        }
    }

    /// <inheritdoc/>
    public Task<WsiFormat> DetectFormatAsync(
        string filePath,
        CancellationToken cancellationToken = default)
    {
        var format = _formatDetector.DetectFormat(filePath);
        return Task.FromResult(format);
    }

    /// <inheritdoc/>
    public async Task<BatchAnonymizationResult> AnonymizeFolderAsync(
        string folderPath,
        AnonymizationOptions options,
        CancellationToken cancellationToken = default,
        Action<int, int, string>? progressCallback = null)
    {
        var stopwatch = Stopwatch.StartNew();

        using (_logger.BeginScope(new Dictionary<string, object>
        {
            ["FolderPath"] = folderPath,
            ["Operation"] = "BatchAnonymization"
        }))
        {
            _logger.LogInformation("Starting batch anonymization for folder: {FolderPath}", folderPath);

            var result = new BatchAnonymizationResult
            {
                InputFolderPath = folderPath,
                OutputFolderPath = options.OutputFolderPath
            };

            try
            {
                // Validate folder exists
                if (!Directory.Exists(folderPath))
                {
                    throw new InvalidFileException(folderPath, "Folder does not exist");
                }

                // Discover all files
                var files = await DiscoverFilesAsync(folderPath, options, cancellationToken);
                result.TotalFiles = files.Count;

                _logger.LogInformation("Discovered {FileCount} files to process", files.Count);

                // Process each file
                int processedCount = 0;
                foreach (var filePath in files)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    var fileName = Path.GetFileName(filePath);
                    processedCount++;

                    // Report progress
                    progressCallback?.Invoke(processedCount, result.TotalFiles, fileName);

                    try
                    {
                        // Determine output path for this file
                        var fileOptions = CreateFileOptions(options, folderPath, filePath);

                        // Anonymize the file
                        var fileResult = await AnonymizeFileAsync(filePath, fileOptions, cancellationToken);

                        result.Results.Add(fileResult);

                        if (fileResult.Success)
                        {
                            result.SuccessCount++;
                            result.TotalOriginalSizeBytes += fileResult.OriginalSizeBytes;
                            result.TotalAnonymizedSizeBytes += fileResult.AnonymizedSizeBytes;
                        }
                        else
                        {
                            result.FailedCount++;
                        }
                    }
                    catch (UnsupportedFormatException)
                    {
                        _logger.LogWarning("Skipping unsupported file: {FileName}", fileName);
                        result.SkippedCount++;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to process file: {FileName}", fileName);
                        result.FailedCount++;
                        result.Results.Add(new AnonymizationResult
                        {
                            Success = false,
                            InputFilePath = filePath,
                            Format = WsiFormat.Unknown,
                            ErrorMessage = ex.Message
                        });
                    }
                }

                stopwatch.Stop();
                result.TotalDurationMs = stopwatch.ElapsedMilliseconds;

                _logger.LogInformation(
                    "Batch anonymization completed: {SuccessCount} succeeded, {FailedCount} failed, {SkippedCount} skipped, Duration: {DurationMs}ms",
                    result.SuccessCount,
                    result.FailedCount,
                    result.SkippedCount,
                    result.TotalDurationMs);

                return result;
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                result.TotalDurationMs = stopwatch.ElapsedMilliseconds;
                _logger.LogError(ex, "Batch anonymization failed for folder: {FolderPath}", folderPath);
                throw new AnonymizationException($"Batch processing failed for folder '{folderPath}'", ex);
            }
        }
    }

    /// <inheritdoc/>
    public Task<List<string>> DiscoverFilesAsync(
        string folderPath,
        AnonymizationOptions options,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Discovering files in folder: {FolderPath}", folderPath);

        var searchOption = options.RecursiveFolderScan 
            ? SearchOption.AllDirectories 
            : SearchOption.TopDirectoryOnly;

        var files = Directory.GetFiles(folderPath, options.FilePattern, searchOption)
            .Where(f => !Path.GetFileName(f).Contains("_anonymized"))
            .ToList();

        _logger.LogInformation("Discovered {FileCount} files matching pattern '{Pattern}'", 
            files.Count, 
            options.FilePattern);

        return Task.FromResult(files);
    }

    private async Task LogAuditTrailAsync(
        AnonymizationResult result,
        AnonymizationOptions options,
        long durationMs)
    {
        try
        {
            var auditLog = new AuditLog
            {
                FileName = Path.GetFileName(result.InputFilePath),
                Format = result.Format,
                Options = options,
                Success = result.Success,
                ErrorMessage = result.ErrorMessage,
                DurationMs = durationMs,
                FileSizeBytes = result.AnonymizedSizeBytes
            };

            await _auditLogger.LogAnonymizationAsync(auditLog);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to log audit trail");
            // Don't throw - audit logging failure shouldn't fail the operation
        }
    }

    private async Task LogFailedAuditTrailAsync(
        string filePath,
        AnonymizationOptions options,
        Exception exception,
        long durationMs)
    {
        try
        {
            var auditLog = new AuditLog
            {
                FileName = Path.GetFileName(filePath),
                Format = WsiFormat.Unknown,
                Options = options,
                Success = false,
                ErrorMessage = exception.Message,
                DurationMs = durationMs,
                FileSizeBytes = File.Exists(filePath) ? new FileInfo(filePath).Length : 0
            };

            await _auditLogger.LogAnonymizationAsync(auditLog);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to log failed audit trail");
            // Don't throw - audit logging failure shouldn't fail the operation
        }
    }

    private AnonymizationOptions CreateFileOptions(
        AnonymizationOptions batchOptions,
        string baseFolderPath,
        string filePath)
    {
        // Clone the batch options for this specific file
        var fileOptions = new AnonymizationOptions
        {
            RemovePatientName = batchOptions.RemovePatientName,
            RemovePatientId = batchOptions.RemovePatientId,
            RemovePatientBirthDate = batchOptions.RemovePatientBirthDate,
            RemoveInstitutionName = batchOptions.RemoveInstitutionName,
            RemovePhysicianNames = batchOptions.RemovePhysicianNames,
            RemoveDates = batchOptions.RemoveDates,
            RemovePrivateTags = batchOptions.RemovePrivateTags,
            PreserveImageData = batchOptions.PreserveImageData,
            OverwriteExisting = batchOptions.OverwriteExisting
        };

        // Determine output path
        if (!string.IsNullOrWhiteSpace(batchOptions.OutputFolderPath))
        {
            // Mirror the directory structure in the output folder
            var relativePath = Path.GetRelativePath(baseFolderPath, filePath);
            var outputPath = Path.Combine(batchOptions.OutputFolderPath, relativePath);

            // Ensure output directory exists
            var outputDir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrWhiteSpace(outputDir) && !Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            fileOptions.OutputPath = outputPath;
        }
        else
        {
            // Output alongside the original file (handled by default behavior)
            fileOptions.OutputPath = null;
        }

        return fileOptions;
    }
}


