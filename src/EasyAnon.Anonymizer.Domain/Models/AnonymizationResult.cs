// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

namespace EasyAnon.Anonymizer.Domain.Models;

/// <summary>
/// Represents the result of an anonymization operation.
/// </summary>
public class AnonymizationResult
{
    /// <summary>
    /// Gets or sets a value indicating whether the anonymization was successful.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Gets or sets the input file path.
    /// </summary>
    public required string InputFilePath { get; set; }

    /// <summary>
    /// Gets or sets the output file path.
    /// </summary>
    public string? OutputFilePath { get; set; }

    /// <summary>
    /// Gets or sets the detected format.
    /// </summary>
    public WsiFormat Format { get; set; }

    /// <summary>
    /// Gets or sets the duration of the operation in milliseconds.
    /// </summary>
    public long DurationMs { get; set; }

    /// <summary>
    /// Gets or sets the original file size in bytes.
    /// </summary>
    public long OriginalSizeBytes { get; set; }

    /// <summary>
    /// Gets or sets the anonymized file size in bytes.
    /// </summary>
    public long AnonymizedSizeBytes { get; set; }

    /// <summary>
    /// Gets or sets the error message if operation failed.
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// Gets or sets the error code if operation failed.
    /// </summary>
    public string? ErrorCode { get; set; }

    /// <summary>
    /// Gets or sets the timestamp when the operation started.
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

