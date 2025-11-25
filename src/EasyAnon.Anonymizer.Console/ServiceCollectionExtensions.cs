// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using EasyAnon.Anonymizer.Application.Extensions;
using EasyAnon.Anonymizer.Infrastructure.Dicom.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;

namespace EasyAnon.Anonymizer.Console;

/// <summary>
/// Extension methods for IServiceCollection.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds all application services to the service collection.
    /// </summary>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Add logging
        services.AddLogging(builder =>
        {
            builder.ClearProviders();
            builder.AddSerilog(dispose: true);
        });

        // Add Application layer (business logic, validators, strategies)
        EasyAnon.Anonymizer.Application.Extensions.ApplicationServiceCollectionExtensions.AddApplicationServices(services);

        // Add format-specific implementations
        services.AddDicomSupport();  // DICOM format handler
        // services.AddSvsSupport();     // Uncomment when SVS is implemented
        // services.AddNdpiSupport();    // Uncomment when NDPI is implemented

        // Register console application
        services.AddTransient<Application>();

        return services;
    }
}

