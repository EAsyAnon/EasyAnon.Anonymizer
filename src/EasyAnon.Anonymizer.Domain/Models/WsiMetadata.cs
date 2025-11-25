// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

namespace EasyAnon.Anonymizer.Domain.Models;

/// <summary>
/// Represents metadata extracted from a file.
/// </summary>
public class WsiMetadata
{
    /// <summary>
    /// Gets or sets the patient name.
    /// </summary>
    public string? PatientName { get; set; }

    /// <summary>
    /// Gets or sets the patient ID.
    /// </summary>
    public string? PatientId { get; set; }

    /// <summary>
    /// Gets or sets the patient birth date.
    /// </summary>
    public DateTime? PatientBirthDate { get; set; }

    /// <summary>
    /// Gets or sets the institution name.
    /// </summary>
    public string? InstitutionName { get; set; }

    /// <summary>
    /// Gets or sets the study date.
    /// </summary>
    public DateTime? StudyDate { get; set; }

    /// <summary>
    /// Gets or sets the study description.
    /// </summary>
    public string? StudyDescription { get; set; }

    /// <summary>
    /// Gets or sets the series description.
    /// </summary>
    public string? SeriesDescription { get; set; }

    /// <summary>
    /// Gets or sets the modality.
    /// </summary>
    public string? Modality { get; set; }

    /// <summary>
    /// Gets or sets the manufacturer.
    /// </summary>
    public string? Manufacturer { get; set; }

    /// <summary>
    /// Gets or sets additional custom metadata.
    /// </summary>
    public Dictionary<string, string> CustomMetadata { get; set; } = new();
}

