// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

namespace EasyAnon.Anonymizer.Domain.Exceptions;

/// <summary>
/// Exception thrown when anonymization process fails.
/// </summary>
public class AnonymizationException : EasyAnonException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AnonymizationException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    public AnonymizationException(string message)
        : base(message, "ANONYMIZATION_FAILED")
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="AnonymizationException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The inner exception.</param>
    public AnonymizationException(string message, Exception innerException)
        : base(message, "ANONYMIZATION_FAILED", innerException)
    {
    }
}

