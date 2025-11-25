// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

namespace EasyAnon.Anonymizer.Domain.Models;

/// <summary>
/// Represents detailed error information.
/// </summary>
public class ErrorDetails
{
    /// <summary>
    /// Gets or sets the error code.
    /// </summary>
    public required string ErrorCode { get; set; }

    /// <summary>
    /// Gets or sets the error message.
    /// </summary>
    public required string Message { get; set; }

    /// <summary>
    /// Gets or sets the stack trace.
    /// </summary>
    public string? StackTrace { get; set; }

    /// <summary>
    /// Gets or sets the inner exception message.
    /// </summary>
    public string? InnerExceptionMessage { get; set; }

    /// <summary>
    /// Gets or sets the timestamp when the error occurred.
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Gets or sets additional context information.
    /// </summary>
    public Dictionary<string, string> Context { get; set; } = new();
}

