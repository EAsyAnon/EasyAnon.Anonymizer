// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using EasyAnon.Anonymizer.Application.Services;
using EasyAnon.Anonymizer.Domain.Interfaces;
using EasyAnon.Anonymizer.Domain.Models;
using Microsoft.Extensions.Logging;
using System.CommandLine;

namespace EasyAnon.Anonymizer.Console;

/// <summary>
/// Main application class handling command-line interface.
/// </summary>
public class Application
{
    private readonly ILogger<Application> _logger;
    private readonly IAnonymizationService _anonymizationService;

    /// <summary>
    /// Initializes a new instance of the <see cref="Application"/> class.
    /// </summary>
    public Application(
        ILogger<Application> logger,
        IAnonymizationService anonymizationService)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _anonymizationService = anonymizationService ?? throw new ArgumentNullException(nameof(anonymizationService));
    }

    /// <summary>
    /// Runs the application with command-line arguments.
    /// </summary>
    public async Task<int> RunAsync(string[] args)
    {
        var rootCommand = BuildRootCommand();
        return await rootCommand.InvokeAsync(args);
    }

    private RootCommand BuildRootCommand()
    {
        var inputOption = new Option<string>(
            aliases: new[] { "--input", "-i" },
            description: "Path to the input file or folder to anonymize")
        {
            IsRequired = true
        };

        var outputOption = new Option<string?>(
            aliases: new[] { "--output", "-o" },
            description: "Path to the output anonymized file (for single file) or folder (for batch processing)")
        {
            IsRequired = false
        };

        var overwriteOption = new Option<bool>(
            aliases: new[] { "--overwrite", "-f" },
            description: "Overwrite output file if it already exists",
            getDefaultValue: () => false);

        var recursiveOption = new Option<bool>(
            aliases: new[] { "--recursive", "-r" },
            description: "Process folders recursively (includes all subfolders)",
            getDefaultValue: () => true);

        var patternOption = new Option<string>(
            aliases: new[] { "--pattern", "-p" },
            description: "File pattern for batch processing (e.g., *.dcm)",
            getDefaultValue: () => "*.*");

        var keepPatientNameOption = new Option<bool>(
            aliases: new[] { "--keep-patient-name" },
            description: "Keep patient name (not recommended)",
            getDefaultValue: () => false);

        var keepPatientIdOption = new Option<bool>(
            aliases: new[] { "--keep-patient-id" },
            description: "Keep patient ID (not recommended)",
            getDefaultValue: () => false);

        var keepDatesOption = new Option<bool>(
            aliases: new[] { "--keep-dates" },
            description: "Keep dates in the file",
            getDefaultValue: () => false);

        var rootCommand = new RootCommand("EasyAnon.Anonymizer - Anonymize files across multiple formats")
        {
            inputOption,
            outputOption,
            overwriteOption,
            recursiveOption,
            patternOption,
            keepPatientNameOption,
            keepPatientIdOption,
            keepDatesOption
        };

        rootCommand.SetHandler(
            async (input, output, overwrite, recursive, pattern, keepPatientName, keepPatientId, keepDates) =>
            {
                await ProcessInputAsync(
                    input,
                    output,
                    overwrite,
                    recursive,
                    pattern,
                    keepPatientName,
                    keepPatientId,
                    keepDates);
            },
            inputOption,
            outputOption,
            overwriteOption,
            recursiveOption,
            patternOption,
            keepPatientNameOption,
            keepPatientIdOption,
            keepDatesOption);

        return rootCommand;
    }

    private async Task ProcessInputAsync(
        string inputPath,
        string? outputPath,
        bool overwrite,
        bool recursive,
        string pattern,
        bool keepPatientName,
        bool keepPatientId,
        bool keepDates)
    {
        System.Console.WriteLine($"EasyAnon Anonymizer");
        System.Console.WriteLine($"===================");
        System.Console.WriteLine();

        // Check if input is a file or folder
        bool isDirectory = Directory.Exists(inputPath);
        bool isFile = File.Exists(inputPath);

        if (!isDirectory && !isFile)
        {
            System.Console.ForegroundColor = ConsoleColor.Red;
            System.Console.WriteLine($"✗ Error: Input path does not exist: {inputPath}");
            System.Console.ResetColor();
            Environment.Exit(1);
            return;
        }

        var options = new AnonymizationOptions
        {
            OutputPath = isFile ? outputPath : null,
            OutputFolderPath = isDirectory ? outputPath : null,
            OverwriteExisting = overwrite,
            RecursiveFolderScan = recursive,
            FilePattern = pattern,
            RemovePatientName = !keepPatientName,
            RemovePatientId = !keepPatientId,
            RemoveDates = !keepDates
        };

        try
        {
            if (isFile)
            {
                await AnonymizeSingleFileAsync(inputPath, options);
            }
            else
            {
                await AnonymizeFolderAsync(inputPath, options);
            }
        }
        catch (Exception ex)
        {
            System.Console.ForegroundColor = ConsoleColor.Red;
            System.Console.WriteLine();
            System.Console.WriteLine($"✗ Error: {ex.Message}");
            System.Console.ResetColor();
            _logger.LogError(ex, "Anonymization failed");
            Environment.Exit(1);
        }
    }

    private async Task AnonymizeSingleFileAsync(string inputPath, AnonymizationOptions options)
    {
        System.Console.WriteLine($"Mode: Single File");
        System.Console.WriteLine($"Input file: {inputPath}");
        System.Console.WriteLine();

        System.Console.WriteLine("Processing...");
        var result = await _anonymizationService.AnonymizeFileAsync(inputPath, options);

        if (result.Success)
        {
            System.Console.ForegroundColor = ConsoleColor.Green;
            System.Console.WriteLine();
            System.Console.WriteLine("✓ Anonymization successful!");
            System.Console.ResetColor();
            System.Console.WriteLine();
            System.Console.WriteLine($"Format:           {result.Format}");
            System.Console.WriteLine($"Output file:      {result.OutputFilePath}");
            System.Console.WriteLine($"Original size:    {FormatBytes(result.OriginalSizeBytes)}");
            System.Console.WriteLine($"Anonymized size:  {FormatBytes(result.AnonymizedSizeBytes)}");
            System.Console.WriteLine($"Duration:         {result.DurationMs}ms");
            System.Console.WriteLine();
            System.Console.WriteLine("Please verify the anonymized file before sharing.");
        }
        else
        {
            System.Console.ForegroundColor = ConsoleColor.Red;
            System.Console.WriteLine($"✗ Anonymization failed: {result.ErrorMessage}");
            System.Console.ResetColor();
            Environment.Exit(1);
        }
    }

    private async Task AnonymizeFolderAsync(string folderPath, AnonymizationOptions options)
    {
        System.Console.WriteLine($"Mode: Batch Processing");
        System.Console.WriteLine($"Input folder: {folderPath}");
        System.Console.WriteLine($"Recursive: {options.RecursiveFolderScan}");
        System.Console.WriteLine($"Pattern: {options.FilePattern}");
        if (!string.IsNullOrWhiteSpace(options.OutputFolderPath))
        {
            System.Console.WriteLine($"Output folder: {options.OutputFolderPath}");
        }
        System.Console.WriteLine();

        System.Console.WriteLine("Discovering files...");

        var result = await _anonymizationService.AnonymizeFolderAsync(
            folderPath,
            options,
            progressCallback: (processed, total, fileName) =>
            {
                System.Console.Write($"\rProcessing {processed}/{total}: {fileName}".PadRight(80));
            });

        System.Console.WriteLine();
        System.Console.WriteLine();

        // Display summary
        DisplayBatchSummary(result);
    }

    private void DisplayBatchSummary(BatchAnonymizationResult result)
    {
        System.Console.WriteLine("======================");
        System.Console.WriteLine("BATCH PROCESSING SUMMARY");
        System.Console.WriteLine("======================");
        System.Console.WriteLine();

        // Overall statistics
        System.Console.WriteLine($"Total files found:    {result.TotalFiles}");
        
        if (result.SuccessCount > 0)
        {
            System.Console.ForegroundColor = ConsoleColor.Green;
            System.Console.WriteLine($"Successfully processed: {result.SuccessCount}");
            System.Console.ResetColor();
        }

        if (result.FailedCount > 0)
        {
            System.Console.ForegroundColor = ConsoleColor.Red;
            System.Console.WriteLine($"Failed:                {result.FailedCount}");
            System.Console.ResetColor();
        }

        if (result.SkippedCount > 0)
        {
            System.Console.ForegroundColor = ConsoleColor.Yellow;
            System.Console.WriteLine($"Skipped (unsupported): {result.SkippedCount}");
            System.Console.ResetColor();
        }

        System.Console.WriteLine();
        System.Console.WriteLine($"Success rate:         {result.SuccessRate:F1}%");
        System.Console.WriteLine($"Total duration:       {result.TotalDurationMs}ms ({FormatDuration(result.TotalDurationMs)})");
        
        if (result.SuccessCount > 0)
        {
            System.Console.WriteLine($"Original size:        {FormatBytes(result.TotalOriginalSizeBytes)}");
            System.Console.WriteLine($"Anonymized size:      {FormatBytes(result.TotalAnonymizedSizeBytes)}");
            var sizeDiff = result.TotalOriginalSizeBytes - result.TotalAnonymizedSizeBytes;
            var percentReduction = result.TotalOriginalSizeBytes > 0 
                ? (double)sizeDiff / result.TotalOriginalSizeBytes * 100 
                : 0;
            System.Console.WriteLine($"Size reduction:       {FormatBytes(sizeDiff)} ({percentReduction:F1}%)");
        }

        System.Console.WriteLine();

        // Show failed files if any
        if (result.FailedCount > 0)
        {
            System.Console.ForegroundColor = ConsoleColor.Red;
            System.Console.WriteLine("Failed files:");
            System.Console.ResetColor();
            foreach (var failedResult in result.Results.Where(r => !r.Success))
            {
                System.Console.WriteLine($"  - {Path.GetFileName(failedResult.InputFilePath)}: {failedResult.ErrorMessage}");
            }
            System.Console.WriteLine();
        }

        // Overall result
        if (result.AllSuccessful)
        {
            System.Console.ForegroundColor = ConsoleColor.Green;
            System.Console.WriteLine("✓ All files processed successfully!");
            System.Console.ResetColor();
        }
        else if (result.SuccessCount > 0)
        {
            System.Console.ForegroundColor = ConsoleColor.Yellow;
            System.Console.WriteLine("⚠ Batch processing completed with some errors or skipped files.");
            System.Console.ResetColor();
        }
        else
        {
            System.Console.ForegroundColor = ConsoleColor.Red;
            System.Console.WriteLine("✗ Batch processing failed - no files were successfully anonymized.");
            System.Console.ResetColor();
            Environment.Exit(1);
        }

        System.Console.WriteLine();
        System.Console.WriteLine("Please verify the anonymized files before sharing.");
    }

    private static string FormatBytes(long bytes)
    {
        string[] sizes = { "B", "KB", "MB", "GB", "TB" };
        double len = bytes;
        int order = 0;
        while (len >= 1024 && order < sizes.Length - 1)
        {
            order++;
            len /= 1024;
        }
        return $"{len:0.##} {sizes[order]}";
    }

    private static string FormatDuration(long milliseconds)
    {
        var timeSpan = TimeSpan.FromMilliseconds(milliseconds);
        if (timeSpan.TotalSeconds < 60)
        {
            return $"{timeSpan.TotalSeconds:F1}s";
        }
        else if (timeSpan.TotalMinutes < 60)
        {
            return $"{timeSpan.TotalMinutes:F1}m";
        }
        else
        {
            return $"{timeSpan.TotalHours:F1}h";
        }
    }
}

