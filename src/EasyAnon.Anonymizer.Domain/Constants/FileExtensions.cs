// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

namespace EasyAnon.Anonymizer.Domain.Constants;

/// <summary>
/// Contains supported file extensions for anonymization.
/// </summary>
public static class FileExtensions
{
    /// <summary>
    /// DICOM file extension.
    /// </summary>
    public const string Dicom = ".dcm";

    /// <summary>
    /// SVS (Aperio) file extension.
    /// </summary>
    public const string Svs = ".svs";

    /// <summary>
    /// NDPI (Hamamatsu) file extension.
    /// </summary>
    public const string Ndpi = ".ndpi";

    /// <summary>
    /// MRXS (MIRAX) file extension.
    /// </summary>
    public const string Mrxs = ".mrxs";

    /// <summary>
    /// Generic TIFF file extension.
    /// </summary>
    public const string Tiff = ".tiff";

    /// <summary>
    /// Alternative TIFF file extension.
    /// </summary>
    public const string Tif = ".tif";

    /// <summary>
    /// Gets all supported file extensions.
    /// </summary>
    public static readonly string[] All = { Dicom, Svs, Ndpi, Mrxs, Tiff, Tif };
}

