// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

namespace EasyAnon.Anonymizer.Domain.Models;

/// <summary>
/// Represents supported file formats for anonymization.
/// </summary>
public enum WsiFormat
{
    /// <summary>
    /// Unknown or unsupported format.
    /// </summary>
    Unknown = 0,

    /// <summary>
    /// DICOM format.
    /// </summary>
    Dicom = 1,

    /// <summary>
    /// SVS (Aperio) format.
    /// </summary>
    Svs = 2,

    /// <summary>
    /// NDPI (Hamamatsu) format.
    /// </summary>
    Ndpi = 3,

    /// <summary>
    /// MRXS (MIRAX) format.
    /// </summary>
    Mrxs = 4,

    /// <summary>
    /// Generic TIFF format.
    /// </summary>
    Tiff = 5
}

