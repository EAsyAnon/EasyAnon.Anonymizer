// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using EasyAnon.Anonymizer.Application.Constants;
using EasyAnon.Anonymizer.Domain.Constants;
using EasyAnon.Anonymizer.Domain.Exceptions;
using EasyAnon.Anonymizer.Domain.Interfaces;
using EasyAnon.Anonymizer.Domain.Models;
using FellowOakDicom;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace EasyAnon.Anonymizer.Infrastructure.Dicom.Handlers;

/// <summary>
/// Format handler for DICOM files.
/// </summary>
public class DicomFormatHandler : IFormatHandler
{
    private readonly ILogger<DicomFormatHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="DicomFormatHandler"/> class.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    public DicomFormatHandler(ILogger<DicomFormatHandler> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc/>
    public WsiFormat SupportedFormat => WsiFormat.Dicom;

    /// <inheritdoc/>
    public bool CanHandle(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            return false;
        }

        var extension = Path.GetExtension(filePath).ToLowerInvariant();
        if (extension != FileExtensions.Dicom)
        {
            return false;
        }

        try
        {
            // Try to open as DICOM file
            var dicomFile = DicomFile.Open(filePath);
            return dicomFile != null;
        }
        catch
        {
            return false;
        }
    }

    /// <inheritdoc/>
    public async Task<AnonymizationResult> AnonymizeAsync(
        string filePath,
        AnonymizationOptions options,
        CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();
        var fileName = Path.GetFileName(filePath);

        _logger.LogInformation(LoggingConstants.StartingAnonymization, fileName, SupportedFormat);

        try
        {
            // Validate file exists
            if (!File.Exists(filePath))
            {
                throw new InvalidFileException(filePath, "File does not exist");
            }

            // Get original file size
            var originalSize = new FileInfo(filePath).Length;

            // Load DICOM file
            var dicomFile = await DicomFile.OpenAsync(filePath);

            // Perform anonymization
            AnonymizeDicomFile(dicomFile, options);

            // Determine output path
            var outputPath = options.OutputPath ?? GetDefaultOutputPath(filePath);

            // Check if we should overwrite
            if (File.Exists(outputPath) && !options.OverwriteExisting)
            {
                throw new InvalidFileException(outputPath, "Output file already exists and overwrite is not enabled");
            }

            // Save anonymized file
            await dicomFile.SaveAsync(outputPath);

            stopwatch.Stop();

            var anonymizedSize = new FileInfo(outputPath).Length;

            _logger.LogInformation(
                LoggingConstants.AnonymizationSuccessful,
                fileName,
                stopwatch.ElapsedMilliseconds,
                anonymizedSize);

            return new AnonymizationResult
            {
                Success = true,
                InputFilePath = filePath,
                OutputFilePath = outputPath,
                Format = SupportedFormat,
                DurationMs = stopwatch.ElapsedMilliseconds,
                OriginalSizeBytes = originalSize,
                AnonymizedSizeBytes = anonymizedSize
            };
        }
        catch (EasyAnonException)
        {
            // Re-throw known exceptions
            throw;
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogError(ex, "Access denied to file: {FilePath}", filePath);
            throw new FileAccessException(filePath, ex);
        }
        catch (IOException ex)
        {
            _logger.LogError(ex, "I/O error processing file: {FilePath}", filePath);
            throw new AnonymizationException($"I/O error processing '{filePath}'", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, LoggingConstants.AnonymizationFailed, fileName);
            throw new AnonymizationException($"Unexpected error processing '{filePath}'", ex);
        }
    }

    /// <inheritdoc/>
    public async Task<WsiMetadata> ExtractMetadataAsync(
        string filePath,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Extracting metadata from: {FileName}", Path.GetFileName(filePath));

        try
        {
            var dicomFile = await DicomFile.OpenAsync(filePath);
            var dataset = dicomFile.Dataset;

            return new WsiMetadata
            {
                PatientName = dataset.GetSingleValueOrDefault(DicomTag.PatientName, string.Empty),
                PatientId = dataset.GetSingleValueOrDefault(DicomTag.PatientID, string.Empty),
                PatientBirthDate = dataset.GetSingleValueOrDefault<DateTime?>(DicomTag.PatientBirthDate, null),
                InstitutionName = dataset.GetSingleValueOrDefault(DicomTag.InstitutionName, string.Empty),
                StudyDate = dataset.GetSingleValueOrDefault<DateTime?>(DicomTag.StudyDate, null),
                StudyDescription = dataset.GetSingleValueOrDefault(DicomTag.StudyDescription, string.Empty),
                SeriesDescription = dataset.GetSingleValueOrDefault(DicomTag.SeriesDescription, string.Empty),
                Modality = dataset.GetSingleValueOrDefault(DicomTag.Modality, string.Empty),
                Manufacturer = dataset.GetSingleValueOrDefault(DicomTag.Manufacturer, string.Empty)
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to extract metadata from file: {FilePath}", filePath);
            throw new AnonymizationException($"Failed to extract metadata from '{filePath}'", ex);
        }
    }

    private void AnonymizeDicomFile(DicomFile dicomFile, AnonymizationOptions options)
    {
        var dataset = dicomFile.Dataset;

        // Remove or anonymize patient information
        if (options.RemovePatientName)
        {
            dataset.AddOrUpdate(DicomTag.PatientName, "ANONYMIZED");
        }

        if (options.RemovePatientId)
        {
            dataset.AddOrUpdate(DicomTag.PatientID, "ANON" + Guid.NewGuid().ToString("N")[..8]);
        }

        if (options.RemovePatientBirthDate)
        {
            dataset.Remove(DicomTag.PatientBirthDate);
        }

        if (options.RemoveInstitutionName)
        {
            dataset.Remove(DicomTag.InstitutionName);
            dataset.Remove(DicomTag.InstitutionAddress);
        }

        if (options.RemovePhysicianNames)
        {
            dataset.Remove(DicomTag.ReferringPhysicianName);
            dataset.Remove(DicomTag.PerformingPhysicianName);
            dataset.Remove(DicomTag.OperatorsName);
        }

        if (options.RemoveDates)
        {
            dataset.Remove(DicomTag.StudyDate);
            dataset.Remove(DicomTag.SeriesDate);
            dataset.Remove(DicomTag.AcquisitionDate);
            dataset.Remove(DicomTag.ContentDate);
            dataset.Remove(DicomTag.StudyTime);
            dataset.Remove(DicomTag.SeriesTime);
            dataset.Remove(DicomTag.AcquisitionTime);
            dataset.Remove(DicomTag.ContentTime);
        }

        if (options.RemovePrivateTags)
        {
            // Remove all private tags
            var privateTags = dataset
                .Where(item => item.Tag.IsPrivate)
                .Select(item => item.Tag)
                .ToList();

            foreach (var tag in privateTags)
            {
                dataset.Remove(tag);
            }
        }

        // Always remove these sensitive tags for medical compliance
        RemoveSensitiveTags(dataset);
    }

    private void RemoveSensitiveTags(DicomDataset dataset)
    {
        // Remove potentially identifying information
        var sensitiveTags = new[]
        {
            DicomTag.PatientAddress,
            DicomTag.PatientTelephoneNumbers,
            DicomTag.PatientMotherBirthName,
            DicomTag.MilitaryRank,
            DicomTag.BranchOfService,
            DicomTag.ReferencedPatientSequence,
            DicomTag.PatientInsurancePlanCodeSequence,
            DicomTag.PatientPrimaryLanguageCodeSequence,
            DicomTag.OtherPatientNames
        };

        foreach (var tag in sensitiveTags)
        {
            if (dataset.Contains(tag))
            {
                dataset.Remove(tag);
            }
        }
    }

    private string GetDefaultOutputPath(string inputPath)
    {
        var directory = Path.GetDirectoryName(inputPath) ?? string.Empty;
        var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(inputPath);
        var extension = Path.GetExtension(inputPath);
        return Path.Combine(directory, $"{fileNameWithoutExtension}_anonymized{extension}");
    }
}

