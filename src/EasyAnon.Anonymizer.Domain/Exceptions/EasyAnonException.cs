// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

namespace EasyAnon.Anonymizer.Domain.Exceptions;

/// <summary>
/// Base exception for all EasyAnon application-specific exceptions.
/// All custom exceptions must inherit from this class.
/// </summary>
public abstract class EasyAnonException : Exception
{
    /// <summary>
    /// Gets the error code associated with this exception.
    /// </summary>
    public string ErrorCode { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="EasyAnonException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="errorCode">The error code.</param>
    protected EasyAnonException(string message, string errorCode)
        : base(message)
    {
        ErrorCode = errorCode;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="EasyAnonException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="errorCode">The error code.</param>
    /// <param name="innerException">The inner exception.</param>
    protected EasyAnonException(string message, string errorCode, Exception innerException)
        : base(message, innerException)
    {
        ErrorCode = errorCode;
    }
}

