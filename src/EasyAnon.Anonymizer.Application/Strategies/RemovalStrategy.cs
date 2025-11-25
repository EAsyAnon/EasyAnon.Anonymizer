// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using EasyAnon.Anonymizer.Domain.Models;

namespace EasyAnon.Anonymizer.Application.Strategies;

/// <summary>
/// Strategy that removes identifiable metadata completely.
/// </summary>
public class RemovalStrategy : IAnonymizationStrategy
{
    /// <inheritdoc/>
    public void ApplyAnonymization(WsiMetadata metadata, AnonymizationOptions options)
    {
        if (options.RemovePatientName)
        {
            metadata.PatientName = null;
        }

        if (options.RemovePatientId)
        {
            metadata.PatientId = null;
        }

        if (options.RemovePatientBirthDate)
        {
            metadata.PatientBirthDate = null;
        }

        if (options.RemoveInstitutionName)
        {
            metadata.InstitutionName = null;
        }

        if (options.RemoveDates)
        {
            metadata.StudyDate = null;
        }
    }
}


