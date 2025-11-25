// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using EasyAnon.Anonymizer.Domain.Models;

namespace EasyAnon.Anonymizer.Application.Strategies;

/// <summary>
/// Interface for anonymization strategies.
/// </summary>
public interface IAnonymizationStrategy
{
    /// <summary>
    /// Applies anonymization to the metadata.
    /// </summary>
    /// <param name="metadata">The metadata to anonymize.</param>
    /// <param name="options">The anonymization options.</param>
    void ApplyAnonymization(WsiMetadata metadata, AnonymizationOptions options);
}


