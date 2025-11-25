// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using EasyAnon.Anonymizer.Domain.Models;
using EasyAnon.Anonymizer.Domain.Interfaces;

namespace EasyAnon.Anonymizer.Application.Services;

/// <summary>
/// Service for detecting file formats.
/// </summary>
public interface IFormatDetector
{
    /// <summary>
    /// Detects the format of a file.
    /// </summary>
    /// <param name="filePath">The path to the file.</param>
    /// <returns>The detected format.</returns>
    WsiFormat DetectFormat(string filePath);
}


