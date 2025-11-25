// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using EasyAnon.Anonymizer.Domain.Models;

namespace EasyAnon.Anonymizer.Domain.Interfaces;

/// <summary>
/// Factory for creating format handlers.
/// </summary>
public interface IFormatHandlerFactory
{
    /// <summary>
    /// Creates a format handler for the specified format.
    /// </summary>
    /// <param name="format">The file format.</param>
    /// <returns>The format handler.</returns>
    IFormatHandler CreateHandler(WsiFormat format);

    /// <summary>
    /// Gets all available format handlers.
    /// </summary>
    /// <returns>Collection of all format handlers.</returns>
    IEnumerable<IFormatHandler> GetAllHandlers();
}

