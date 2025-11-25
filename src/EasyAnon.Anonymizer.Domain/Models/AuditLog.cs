// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

namespace EasyAnon.Anonymizer.Domain.Models;

/// <summary>
/// Represents an audit log entry for an anonymization operation.
/// </summary>
public class AuditLog
{
    /// <summary>
    /// Gets or sets the timestamp (UTC) when the operation occurred.
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Gets or sets the operation type.
    /// </summary>
    public string Operation { get; set; } = "Anonymization";

    /// <summary>
    /// Gets or sets the file name (not full path for privacy).
    /// </summary>
    public required string FileName { get; set; }

    /// <summary>
    /// Gets or sets the detected format.
    /// </summary>
    public WsiFormat Format { get; set; }

    /// <summary>
    /// Gets or sets the anonymization options used.
    /// </summary>
    public required AnonymizationOptions Options { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the operation was successful.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Gets or sets the error message if operation failed.
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// Gets or sets the duration of the operation in milliseconds.
    /// </summary>
    public long DurationMs { get; set; }

    /// <summary>
    /// Gets or sets the file size in bytes.
    /// </summary>
    public long FileSizeBytes { get; set; }

    /// <summary>
    /// Gets or sets the machine name where the operation was performed.
    /// </summary>
    public string MachineName { get; set; } = Environment.MachineName;

    /// <summary>
    /// Gets or sets the user name who performed the operation.
    /// </summary>
    public string UserName { get; set; } = Environment.UserName;
}

