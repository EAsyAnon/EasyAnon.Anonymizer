// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using EasyAnon.Anonymizer.Domain.Models;
using EasyAnon.Anonymizer.Domain.Interfaces;

namespace EasyAnon.Anonymizer.Application.Services;

/// <summary>
/// Service for logging audit trail information.
/// </summary>
public interface IAuditLogger
{
    /// <summary>
    /// Logs an anonymization operation asynchronously.
    /// </summary>
    /// <param name="auditLog">The audit log entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    Task LogAnonymizationAsync(
        AuditLog auditLog,
        CancellationToken cancellationToken = default);
}


