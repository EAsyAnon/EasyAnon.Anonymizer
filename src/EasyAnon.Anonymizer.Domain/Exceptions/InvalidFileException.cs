// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

namespace EasyAnon.Anonymizer.Domain.Exceptions;

/// <summary>
/// Exception thrown when a file is invalid or corrupted.
/// </summary>
public class InvalidFileException : EasyAnonException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidFileException"/> class.
    /// </summary>
    /// <param name="filePath">The path to the invalid file.</param>
    /// <param name="reason">The reason why the file is invalid.</param>
    public InvalidFileException(string filePath, string reason)
        : base($"Invalid file '{filePath}': {reason}", "INVALID_FILE")
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidFileException"/> class.
    /// </summary>
    /// <param name="filePath">The path to the invalid file.</param>
    /// <param name="reason">The reason why the file is invalid.</param>
    /// <param name="innerException">The inner exception.</param>
    public InvalidFileException(string filePath, string reason, Exception innerException)
        : base($"Invalid file '{filePath}': {reason}", "INVALID_FILE", innerException)
    {
    }
}

