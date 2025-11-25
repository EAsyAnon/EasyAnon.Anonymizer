// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using EasyAnon.Anonymizer.Domain.Models;
using EasyAnon.Anonymizer.Domain.Interfaces;

namespace EasyAnon.Anonymizer.Application.Services;

/// <summary>
/// Service for anonymizing files.
/// </summary>
public interface IAnonymizationService
{
    /// <summary>
    /// Anonymizes a file asynchronously.
    /// </summary>
    /// <param name="filePath">The path to the file to anonymize.</param>
    /// <param name="options">The anonymization options.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The anonymization result.</returns>
    Task<AnonymizationResult> AnonymizeFileAsync(
        string filePath,
        AnonymizationOptions options,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Detects the format of a file asynchronously.
    /// </summary>
    /// <param name="filePath">The path to the file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The detected format.</returns>
    Task<WsiFormat> DetectFormatAsync(
        string filePath,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Anonymizes all supported files in a folder asynchronously.
    /// </summary>
    /// <param name="folderPath">The path to the folder containing files to anonymize.</param>
    /// <param name="options">The anonymization options.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <param name="progressCallback">Optional callback for progress updates (filesProcessed, totalFiles, currentFileName).</param>
    /// <returns>The batch anonymization result.</returns>
    Task<BatchAnonymizationResult> AnonymizeFolderAsync(
        string folderPath,
        AnonymizationOptions options,
        CancellationToken cancellationToken = default,
        Action<int, int, string>? progressCallback = null);

    /// <summary>
    /// Discovers all supported files in a folder.
    /// </summary>
    /// <param name="folderPath">The path to the folder.</param>
    /// <param name="options">The anonymization options (for pattern and recursive settings).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>List of file paths that can be processed.</returns>
    Task<List<string>> DiscoverFilesAsync(
        string folderPath,
        AnonymizationOptions options,
        CancellationToken cancellationToken = default);
}


