// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using EasyAnon.Anonymizer.Domain.Models;

namespace EasyAnon.Anonymizer.Application.Strategies;

/// <summary>
/// Strategy that replaces identifiable metadata with dummy data.
/// </summary>
public class ReplacementStrategy : IAnonymizationStrategy
{
    /// <inheritdoc/>
    public void ApplyAnonymization(WsiMetadata metadata, AnonymizationOptions options)
    {
        if (options.RemovePatientName)
        {
            metadata.PatientName = "ANONYMIZED";
        }

        if (options.RemovePatientId)
        {
            metadata.PatientId = "ANON" + Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        }

        if (options.RemovePatientBirthDate)
        {
            metadata.PatientBirthDate = new DateTime(1900, 1, 1);
        }

        if (options.RemoveInstitutionName)
        {
            metadata.InstitutionName = "ANONYMIZED INSTITUTION";
        }

        if (options.RemoveDates)
        {
            metadata.StudyDate = new DateTime(1900, 1, 1);
        }
    }
}


