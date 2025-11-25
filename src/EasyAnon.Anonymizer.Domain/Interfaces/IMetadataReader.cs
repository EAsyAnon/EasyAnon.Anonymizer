// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using EasyAnon.Anonymizer.Domain.Models;

namespace EasyAnon.Anonymizer.Domain.Interfaces;

/// <summary>
/// Interface for reading metadata from files.
/// </summary>
public interface IMetadataReader
{
    /// <summary>
    /// Reads metadata from a file asynchronously.
    /// </summary>
    /// <param name="filePath">The file path.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The extracted metadata.</returns>
    Task<WsiMetadata> ReadMetadataAsync(
        string filePath,
        CancellationToken cancellationToken = default);
}

