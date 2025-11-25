// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using EasyAnon.Anonymizer.Domain.Models;

namespace EasyAnon.Anonymizer.Domain.Interfaces;

/// <summary>
/// Interface for writing metadata to files.
/// </summary>
public interface IMetadataWriter
{
    /// <summary>
    /// Writes metadata to a file asynchronously.
    /// </summary>
    /// <param name="filePath">The file path.</param>
    /// <param name="metadata">The metadata to write.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    Task WriteMetadataAsync(
        string filePath,
        WsiMetadata metadata,
        CancellationToken cancellationToken = default);
}

