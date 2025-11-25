// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using EasyAnon.Anonymizer.Domain.Models;

namespace EasyAnon.Anonymizer.Application.Validators;

/// <summary>
/// Validator for anonymization options.
/// </summary>
public class OptionsValidator : IOptionsValidator
{
    /// <inheritdoc/>
    public bool Validate(AnonymizationOptions options, out string? errorMessage)
    {
        errorMessage = null;

        if (options == null)
        {
            errorMessage = "Options cannot be null";
            return false;
        }

        // Check if output path is valid (if specified)
        if (!string.IsNullOrWhiteSpace(options.OutputPath))
        {
            try
            {
                var directory = Path.GetDirectoryName(options.OutputPath);
                if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
                {
                    errorMessage = $"Output directory does not exist: {directory}";
                    return false;
                }
            }
            catch (Exception ex)
            {
                errorMessage = $"Invalid output path: {ex.Message}";
                return false;
            }
        }

        return true;
    }
}


