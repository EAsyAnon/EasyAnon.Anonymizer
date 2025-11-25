// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using EasyAnon.Anonymizer.Domain.Interfaces;
using EasyAnon.Anonymizer.Infrastructure.Dicom.Handlers;
using Microsoft.Extensions.DependencyInjection;

namespace EasyAnon.Anonymizer.Infrastructure.Dicom.Extensions;

/// <summary>
/// Extension methods for registering DICOM services.
/// </summary>
public static class DicomServiceCollectionExtensions
{
    /// <summary>
    /// Adds DICOM format support to the service collection.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddDicomSupport(this IServiceCollection services)
    {
        services.AddSingleton<IFormatHandler, DicomFormatHandler>();
        return services;
    }
}

