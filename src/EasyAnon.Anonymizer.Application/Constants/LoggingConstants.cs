// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

namespace EasyAnon.Anonymizer.Application.Constants;

/// <summary>
/// Contains logging message templates and constants.
/// </summary>
public static class LoggingConstants
{
    /// <summary>
    /// Log message for starting anonymization.
    /// </summary>
    public const string StartingAnonymization = "Starting anonymization for file: {FileName}, Format: {Format}";

    /// <summary>
    /// Log message for successful anonymization.
    /// </summary>
    public const string AnonymizationSuccessful = "Successfully anonymized file: {FileName}, Duration: {DurationMs}ms, Size: {SizeBytes} bytes";

    /// <summary>
    /// Log message for failed anonymization.
    /// </summary>
    public const string AnonymizationFailed = "Failed to anonymize file: {FileName}";

    /// <summary>
    /// Log message for format detection.
    /// </summary>
    public const string FormatDetected = "Detected format: {Format} for file: {FileName}";

    /// <summary>
    /// Log message for format detection failure.
    /// </summary>
    public const string FormatDetectionFailed = "Could not detect format for file: {FileName}";

    /// <summary>
    /// Log message for validation.
    /// </summary>
    public const string ValidationStarted = "Validating file: {FileName}";

    /// <summary>
    /// Log message for validation success.
    /// </summary>
    public const string ValidationSuccessful = "File validation successful: {FileName}";

    /// <summary>
    /// Log message for validation failure.
    /// </summary>
    public const string ValidationFailed = "File validation failed: {FileName}, Reason: {Reason}";
}


