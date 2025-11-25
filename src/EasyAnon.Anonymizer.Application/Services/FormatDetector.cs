// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using EasyAnon.Anonymizer.Application.Constants;
using EasyAnon.Anonymizer.Domain.Constants;
using EasyAnon.Anonymizer.Domain.Interfaces;
using EasyAnon.Anonymizer.Domain.Models;
using Microsoft.Extensions.Logging;

namespace EasyAnon.Anonymizer.Application.Services;

/// <summary>
/// Service for detecting file formats.
/// </summary>
public class FormatDetector : IFormatDetector
{
    private readonly ILogger<FormatDetector> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="FormatDetector"/> class.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    public FormatDetector(ILogger<FormatDetector> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc/>
    public WsiFormat DetectFormat(string filePath)
    {
        var fileName = Path.GetFileName(filePath);
        _logger.LogInformation("Detecting format for file: {FileName}", fileName);

        if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
        {
            _logger.LogWarning(LoggingConstants.FormatDetectionFailed, fileName);
            return WsiFormat.Unknown;
        }

        var extension = Path.GetExtension(filePath).ToLowerInvariant();

        var format = extension switch
        {
            FileExtensions.Dicom => WsiFormat.Dicom,
            FileExtensions.Svs => WsiFormat.Svs,
            FileExtensions.Ndpi => WsiFormat.Ndpi,
            FileExtensions.Mrxs => WsiFormat.Mrxs,
            FileExtensions.Tiff or FileExtensions.Tif => WsiFormat.Tiff,
            _ => WsiFormat.Unknown
        };

        _logger.LogInformation(LoggingConstants.FormatDetected, format, fileName);
        return format;
    }
}


