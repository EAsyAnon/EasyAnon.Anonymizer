// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using EasyAnon.Anonymizer.Application.Services;
using EasyAnon.Anonymizer.Application.Strategies;
using EasyAnon.Anonymizer.Application.Validators;
using EasyAnon.Anonymizer.Domain.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace EasyAnon.Anonymizer.Application.Extensions;

/// <summary>
/// Extension methods for registering Application services.
/// </summary>
public static class ApplicationServiceCollectionExtensions
{
    /// <summary>
    /// Adds Application layer services to the service collection.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Register strategies
        services.AddSingleton<IAnonymizationStrategy, RemovalStrategy>();
        services.AddSingleton<IAnonymizationStrategy, ReplacementStrategy>();
        services.AddSingleton<IAnonymizationStrategy, HashingStrategy>();

        // Register validators
        services.AddSingleton<IFileValidator, FileValidator>();
        services.AddSingleton<IOptionsValidator, OptionsValidator>();

        // Register core services
        services.AddSingleton<IFormatDetector, FormatDetector>();
        services.AddSingleton<IAuditLogger, AuditLogger>();
        services.AddScoped<IAnonymizationService, AnonymizationService>();

        return services;
    }
}

