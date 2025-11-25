// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

namespace EasyAnon.Anonymizer.Domain.Models;

/// <summary>
/// Represents the result of file validation.
/// </summary>
public class FileValidationResult
{
    /// <summary>
    /// Gets or sets a value indicating whether the file is valid.
    /// </summary>
    public bool IsValid { get; set; }

    /// <summary>
    /// Gets or sets the validation error message if invalid.
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// Gets or sets the detected format.
    /// </summary>
    public WsiFormat DetectedFormat { get; set; }

    /// <summary>
    /// Gets or sets the file size in bytes.
    /// </summary>
    public long FileSizeBytes { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the file exists.
    /// </summary>
    public bool FileExists { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the file is readable.
    /// </summary>
    public bool IsReadable { get; set; }

    /// <summary>
    /// Creates a successful validation result.
    /// </summary>
    public static FileValidationResult Success(WsiFormat format, long fileSize)
    {
        return new FileValidationResult
        {
            IsValid = true,
            DetectedFormat = format,
            FileSizeBytes = fileSize,
            FileExists = true,
            IsReadable = true
        };
    }

    /// <summary>
    /// Creates a failed validation result.
    /// </summary>
    public static FileValidationResult Failure(string errorMessage)
    {
        return new FileValidationResult
        {
            IsValid = false,
            ErrorMessage = errorMessage,
            DetectedFormat = WsiFormat.Unknown
        };
    }
}

