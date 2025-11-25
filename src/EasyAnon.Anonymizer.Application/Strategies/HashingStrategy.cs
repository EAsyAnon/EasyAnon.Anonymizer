// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using EasyAnon.Anonymizer.Domain.Models;
using System.Security.Cryptography;
using System.Text;

namespace EasyAnon.Anonymizer.Application.Strategies;

/// <summary>
/// Strategy that hashes identifiable metadata for de-identification.
/// </summary>
public class HashingStrategy : IAnonymizationStrategy
{
    /// <inheritdoc/>
    public void ApplyAnonymization(WsiMetadata metadata, AnonymizationOptions options)
    {
        if (options.RemovePatientName && !string.IsNullOrWhiteSpace(metadata.PatientName))
        {
            metadata.PatientName = HashString(metadata.PatientName);
        }

        if (options.RemovePatientId && !string.IsNullOrWhiteSpace(metadata.PatientId))
        {
            metadata.PatientId = HashString(metadata.PatientId);
        }

        if (options.RemovePatientBirthDate && metadata.PatientBirthDate.HasValue)
        {
            // Hash the date and use as a seed for a consistent but anonymized date
            var hash = HashString(metadata.PatientBirthDate.Value.ToString("yyyy-MM-dd"));
            metadata.PatientBirthDate = new DateTime(1900, 1, 1);
        }

        if (options.RemoveInstitutionName && !string.IsNullOrWhiteSpace(metadata.InstitutionName))
        {
            metadata.InstitutionName = HashString(metadata.InstitutionName);
        }
    }

    private static string HashString(string input)
    {
        var bytes = Encoding.UTF8.GetBytes(input);
        var hashBytes = SHA256.HashData(bytes);
        return Convert.ToHexString(hashBytes)[..16]; // Use first 16 characters
    }
}


