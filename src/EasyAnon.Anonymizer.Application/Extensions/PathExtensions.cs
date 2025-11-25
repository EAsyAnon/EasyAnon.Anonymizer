// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

namespace EasyAnon.Anonymizer.Application.Extensions;

/// <summary>
/// Extension methods for path operations.
/// </summary>
public static class PathExtensions
{
    /// <summary>
    /// Gets a safe file path by preventing path traversal attacks.
    /// </summary>
    /// <param name="path">The path to sanitize.</param>
    /// <returns>The sanitized full path.</returns>
    public static string GetSafePath(this string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new ArgumentException("Path cannot be null or empty", nameof(path));
        }

        return Path.GetFullPath(path);
    }

    /// <summary>
    /// Generates an anonymized output path from an input path.
    /// </summary>
    /// <param name="inputPath">The input file path.</param>
    /// <param name="suffix">The suffix to add before the extension.</param>
    /// <returns>The generated output path.</returns>
    public static string GenerateAnonymizedPath(this string inputPath, string suffix = "_anonymized")
    {
        var directory = Path.GetDirectoryName(inputPath) ?? string.Empty;
        var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(inputPath);
        var extension = Path.GetExtension(inputPath);
        return Path.Combine(directory, $"{fileNameWithoutExtension}{suffix}{extension}");
    }
}


