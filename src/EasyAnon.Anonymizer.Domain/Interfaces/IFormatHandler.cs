// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using EasyAnon.Anonymizer.Domain.Models;

namespace EasyAnon.Anonymizer.Domain.Interfaces;

/// <summary>
/// Interface for format-specific handlers.
/// </summary>
public interface IFormatHandler
{
    /// <summary>
    /// Gets the format this handler supports.
    /// </summary>
    WsiFormat SupportedFormat { get; }

    /// <summary>
    /// Determines whether this handler can handle the specified file.
    /// </summary>
    /// <param name="filePath">The file path to check.</param>
    /// <returns>True if this handler can process the file; otherwise, false.</returns>
    bool CanHandle(string filePath);

    /// <summary>
    /// Anonymizes the specified file asynchronously.
    /// </summary>
    /// <param name="filePath">The path to the file to anonymize.</param>
    /// <param name="options">The anonymization options.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The anonymization result.</returns>
    Task<AnonymizationResult> AnonymizeAsync(
        string filePath, 
        AnonymizationOptions options,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Extracts metadata from the specified file asynchronously.
    /// </summary>
    /// <param name="filePath">The path to the file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The extracted metadata.</returns>
    Task<WsiMetadata> ExtractMetadataAsync(
        string filePath,
        CancellationToken cancellationToken = default);
}

