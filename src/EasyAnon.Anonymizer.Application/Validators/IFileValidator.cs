// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using EasyAnon.Anonymizer.Domain.Models;
using EasyAnon.Anonymizer.Domain.Interfaces;

namespace EasyAnon.Anonymizer.Application.Validators;

/// <summary>
/// Interface for file validation.
/// </summary>
public interface IFileValidator
{
    /// <summary>
    /// Validates a file.
    /// </summary>
    /// <param name="filePath">The file path to validate.</param>
    /// <returns>The validation result.</returns>
    FileValidationResult Validate(string filePath);
}


