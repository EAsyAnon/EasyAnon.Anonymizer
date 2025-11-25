// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

namespace EasyAnon.Anonymizer.Domain.Models;

/// <summary>
/// Represents the result of a batch anonymization operation.
/// </summary>
public class BatchAnonymizationResult
{
    /// <summary>
    /// Gets or sets the total number of files discovered.
    /// </summary>
    public int TotalFiles { get; set; }

    /// <summary>
    /// Gets or sets the number of successfully anonymized files.
    /// </summary>
    public int SuccessCount { get; set; }

    /// <summary>
    /// Gets or sets the number of failed anonymization attempts.
    /// </summary>
    public int FailedCount { get; set; }

    /// <summary>
    /// Gets or sets the number of skipped files (unsupported format).
    /// </summary>
    public int SkippedCount { get; set; }

    /// <summary>
    /// Gets or sets the total duration of the batch operation in milliseconds.
    /// </summary>
    public long TotalDurationMs { get; set; }

    /// <summary>
    /// Gets or sets the total original size in bytes.
    /// </summary>
    public long TotalOriginalSizeBytes { get; set; }

    /// <summary>
    /// Gets or sets the total anonymized size in bytes.
    /// </summary>
    public long TotalAnonymizedSizeBytes { get; set; }

    /// <summary>
    /// Gets or sets the list of individual file results.
    /// </summary>
    public List<AnonymizationResult> Results { get; set; } = new();

    /// <summary>
    /// Gets or sets the input folder path.
    /// </summary>
    public string? InputFolderPath { get; set; }

    /// <summary>
    /// Gets or sets the output folder path.
    /// </summary>
    public string? OutputFolderPath { get; set; }

    /// <summary>
    /// Gets or sets the timestamp when the operation started.
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Gets a value indicating whether all files were processed successfully.
    /// </summary>
    public bool AllSuccessful => FailedCount == 0 && SkippedCount == 0 && SuccessCount == TotalFiles;

    /// <summary>
    /// Gets the success rate as a percentage.
    /// </summary>
    public double SuccessRate => TotalFiles > 0 ? (double)SuccessCount / TotalFiles * 100 : 0;
}


