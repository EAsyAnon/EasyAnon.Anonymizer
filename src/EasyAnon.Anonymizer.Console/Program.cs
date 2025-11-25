// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using EasyAnon.Anonymizer.Console;
using EasyAnon.Anonymizer.Domain.Exceptions;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

// Configure Serilog as early as possible
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .Enrich.WithMachineName()
    .Enrich.WithThreadId()
    .WriteTo.Console(outputTemplate: 
        "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
    .WriteTo.File("logs/easyanon-.txt", 
        rollingInterval: RollingInterval.Day,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

try
{
    Log.Information("EasyAnon.Anonymizer starting...");

    // Build service provider
    var services = new ServiceCollection();
    services.AddApplicationServices();
    var serviceProvider = services.BuildServiceProvider();

    // Run application
    var application = serviceProvider.GetRequiredService<Application>();
    return await application.RunAsync(args);
}
catch (EasyAnonException ex)
{
    // Known application exceptions
    Log.Error(ex, "Application error: {Message}", ex.Message);
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"Error: {ex.Message}");
    Console.ResetColor();
    return 1;
}
catch (Exception ex)
{
    // Unexpected exceptions
    Log.Fatal(ex, "Unhandled exception occurred");
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("A fatal error occurred. Please check the log file for details.");
    Console.ResetColor();
    return 2;
}
finally
{
    Log.Information("EasyAnon.Anonymizer shutting down");
    await Log.CloseAndFlushAsync();
}

