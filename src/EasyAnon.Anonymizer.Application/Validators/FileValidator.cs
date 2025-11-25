// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using EasyAnon.Anonymizer.Application.Constants;
using EasyAnon.Anonymizer.Domain.Models;
using EasyAnon.Anonymizer.Application.Services;
using EasyAnon.Anonymizer.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace EasyAnon.Anonymizer.Application.Validators;

/// <summary>
/// Validator for file validation.
/// </summary>
public class FileValidator : IFileValidator
{
    private readonly ILogger<FileValidator> _logger;
    private readonly IFormatDetector _formatDetector;

    /// <summary>
    /// Initializes a new instance of the <see cref="FileValidator"/> class.
    /// </summary>
    public FileValidator(
        ILogger<FileValidator> logger,
        IFormatDetector formatDetector)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _formatDetector = formatDetector ?? throw new ArgumentNullException(nameof(formatDetector));
    }

    /// <inheritdoc/>
    public FileValidationResult Validate(string filePath)
    {
        _logger.LogInformation(LoggingConstants.ValidationStarted, Path.GetFileName(filePath));

        // Check if path is null or empty
        if (string.IsNullOrWhiteSpace(filePath))
        {
            _logger.LogWarning(LoggingConstants.ValidationFailed, filePath, "Path is null or empty");
            return FileValidationResult.Failure("File path is null or empty");
        }

        // Check if file exists
        if (!File.Exists(filePath))
        {
            _logger.LogWarning(LoggingConstants.ValidationFailed, Path.GetFileName(filePath), "File does not exist");
            return FileValidationResult.Failure($"File does not exist: {filePath}");
        }

        // Check if file is readable
        try
        {
            using var stream = File.OpenRead(filePath);
        }
        catch (UnauthorizedAccessException)
        {
            _logger.LogWarning(LoggingConstants.ValidationFailed, Path.GetFileName(filePath), "Access denied");
            return FileValidationResult.Failure($"Access denied to file: {filePath}");
        }
        catch (IOException ex)
        {
            _logger.LogWarning(ex, LoggingConstants.ValidationFailed, Path.GetFileName(filePath), "I/O error");
            return FileValidationResult.Failure($"Cannot read file: {ex.Message}");
        }

        // Detect format
        var format = _formatDetector.DetectFormat(filePath);
        if (format == WsiFormat.Unknown)
        {
            _logger.LogWarning(LoggingConstants.ValidationFailed, Path.GetFileName(filePath), "Unknown format");
            return FileValidationResult.Failure($"Unknown or unsupported file format: {filePath}");
        }

        // Get file size
        var fileSize = new FileInfo(filePath).Length;

        _logger.LogInformation(LoggingConstants.ValidationSuccessful, Path.GetFileName(filePath));

        return FileValidationResult.Success(format, fileSize);
    }
}


