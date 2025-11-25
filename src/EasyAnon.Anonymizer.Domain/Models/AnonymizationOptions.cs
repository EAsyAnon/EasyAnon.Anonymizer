// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

namespace EasyAnon.Anonymizer.Domain.Models;

/// <summary>
/// Configuration options for anonymization operations.
/// </summary>
public class AnonymizationOptions
{
    /// <summary>
    /// Gets or sets a value indicating whether to remove patient name.
    /// </summary>
    public bool RemovePatientName { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether to remove patient ID.
    /// </summary>
    public bool RemovePatientId { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether to remove patient birth date.
    /// </summary>
    public bool RemovePatientBirthDate { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether to remove institution name.
    /// </summary>
    public bool RemoveInstitutionName { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether to remove physician names.
    /// </summary>
    public bool RemovePhysicianNames { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether to remove dates.
    /// </summary>
    public bool RemoveDates { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether to remove all private tags.
    /// </summary>
    public bool RemovePrivateTags { get; set; } = true;

    /// <summary>
    /// Gets or sets the output file path (optional).
    /// </summary>
    public string? OutputPath { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to overwrite existing output file.
    /// </summary>
    public bool OverwriteExisting { get; set; } = false;

    /// <summary>
    /// Gets or sets a value indicating whether to preserve image data integrity.
    /// </summary>
    public bool PreserveImageData { get; set; } = true;

    /// <summary>
    /// Gets or sets the output folder path for batch operations (optional).
    /// </summary>
    public string? OutputFolderPath { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to scan folders recursively.
    /// </summary>
    public bool RecursiveFolderScan { get; set; } = true;

    /// <summary>
    /// Gets or sets the file pattern for filtering files in batch operations.
    /// </summary>
    public string FilePattern { get; set; } = "*.*";
}

