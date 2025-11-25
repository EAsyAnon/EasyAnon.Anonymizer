// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

namespace EasyAnon.Anonymizer.Domain.Constants;

/// <summary>
/// Contains all error codes used throughout the application.
/// </summary>
public static class ErrorCodes
{
    /// <summary>
    /// Error code for unsupported file format.
    /// </summary>
    public const string UnsupportedFormat = "UNSUPPORTED_FORMAT";

    /// <summary>
    /// Error code for anonymization failure.
    /// </summary>
    public const string AnonymizationFailed = "ANONYMIZATION_FAILED";

    /// <summary>
    /// Error code for invalid file.
    /// </summary>
    public const string InvalidFile = "INVALID_FILE";

    /// <summary>
    /// Error code for file access denied.
    /// </summary>
    public const string FileAccessDenied = "FILE_ACCESS_DENIED";

    /// <summary>
    /// Error code for configuration error.
    /// </summary>
    public const string ConfigurationError = "CONFIGURATION_ERROR";
}

