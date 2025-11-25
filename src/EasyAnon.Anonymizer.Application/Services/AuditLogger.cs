// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using EasyAnon.Anonymizer.Domain.Models;
using EasyAnon.Anonymizer.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace EasyAnon.Anonymizer.Application.Services;

/// <summary>
/// Service for logging audit trail information.
/// </summary>
public class AuditLogger : IAuditLogger
{
    private readonly ILogger<AuditLogger> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="AuditLogger"/> class.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    public AuditLogger(ILogger<AuditLogger> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc/>
    public Task LogAnonymizationAsync(
        AuditLog auditLog,
        CancellationToken cancellationToken = default)
    {
        if (auditLog == null)
        {
            throw new ArgumentNullException(nameof(auditLog));
        }

        var auditEntry = new
        {
            auditLog.Timestamp,
            auditLog.Operation,
            auditLog.FileName,
            Format = auditLog.Format.ToString(),
            auditLog.Success,
            auditLog.ErrorMessage,
            auditLog.DurationMs,
            auditLog.FileSizeBytes,
            auditLog.MachineName,
            auditLog.UserName,
            Options = new
            {
                auditLog.Options.RemovePatientName,
                auditLog.Options.RemovePatientId,
                auditLog.Options.RemovePatientBirthDate,
                auditLog.Options.RemoveInstitutionName,
                auditLog.Options.RemovePhysicianNames,
                auditLog.Options.RemoveDates,
                auditLog.Options.RemovePrivateTags
            }
        };

        if (auditLog.Success)
        {
            _logger.LogInformation("Audit: {@AuditEntry}", auditEntry);
        }
        else
        {
            _logger.LogWarning("Audit (Failed): {@AuditEntry}", auditEntry);
        }

        return Task.CompletedTask;
    }
}


