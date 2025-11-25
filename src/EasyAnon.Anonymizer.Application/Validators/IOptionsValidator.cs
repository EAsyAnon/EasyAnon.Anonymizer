// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using EasyAnon.Anonymizer.Domain.Models;

namespace EasyAnon.Anonymizer.Application.Validators;

/// <summary>
/// Interface for validating anonymization options.
/// </summary>
public interface IOptionsValidator
{
    /// <summary>
    /// Validates anonymization options.
    /// </summary>
    /// <param name="options">The options to validate.</param>
    /// <param name="errorMessage">The error message if validation fails.</param>
    /// <returns>True if options are valid; otherwise, false.</returns>
    bool Validate(AnonymizationOptions options, out string? errorMessage);
}


