// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

namespace EasyAnon.Anonymizer.Domain.Exceptions;

/// <summary>
/// Exception thrown when an unsupported file format is encountered.
/// </summary>
public class UnsupportedFormatException : EasyAnonException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UnsupportedFormatException"/> class.
    /// </summary>
    /// <param name="filePath">The path to the unsupported file.</param>
    public UnsupportedFormatException(string filePath)
        : base($"Unsupported file format: {filePath}", "UNSUPPORTED_FORMAT")
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="UnsupportedFormatException"/> class.
    /// </summary>
    /// <param name="filePath">The path to the unsupported file.</param>
    /// <param name="innerException">The inner exception.</param>
    public UnsupportedFormatException(string filePath, Exception innerException)
        : base($"Unsupported file format: {filePath}", "UNSUPPORTED_FORMAT", innerException)
    {
    }
}

