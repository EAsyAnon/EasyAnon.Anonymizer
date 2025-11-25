// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

namespace EasyAnon.Anonymizer.Domain.Exceptions;

/// <summary>
/// Exception thrown when file access is denied.
/// </summary>
public class FileAccessException : EasyAnonException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="FileAccessException"/> class.
    /// </summary>
    /// <param name="filePath">The path to the inaccessible file.</param>
    public FileAccessException(string filePath)
        : base($"Cannot access file: {filePath}", "FILE_ACCESS_DENIED")
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="FileAccessException"/> class.
    /// </summary>
    /// <param name="filePath">The path to the inaccessible file.</param>
    /// <param name="innerException">The inner exception.</param>
    public FileAccessException(string filePath, Exception innerException)
        : base($"Cannot access file: {filePath}", "FILE_ACCESS_DENIED", innerException)
    {
    }
}

