using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureDataDemo.Api.Models;
using SecureDataDemo.Infrastructure.Auditing;
using SecureDataDemo.Infrastructure.Data;
using SecureDataDemo.Infrastructure.Services;

namespace SecureDataDemo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuditLogsController(SecureDataDbContext context, ILogger<AuditLogsController> logger,
    IAuditLogger auditLogger) : ControllerBase
{

    /// <summary>
    /// Get latest audit log entries.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AuditLogDto>>> GetAuditLogs(
        [FromQuery] int limit = 50)
    {
        if (limit > 1000)
        {
            limit = 1000; // Cap maximum results
        }

        var logs = await context.AuditLogs
            .OrderByDescending(a => a.Timestamp)
            .Take(limit)
            .Select(a => new AuditLogDto
            {
                Id = a.Id,
                Timestamp = a.Timestamp,
                Actor = a.Actor,
                Action = a.Action,
                EntityName = a.EntityName,
                EntityId = a.EntityId,
                Details = a.Details
                // Note: Hash and PreviousHash not exposed in this basic view
            })
            .ToListAsync();

        // TODO: Consider access control - who should be able to view audit logs?
        // In a real system, this endpoint should be restricted to admins only.

        return Ok(logs);
    }

    /// <summary>
    /// Get audit logs for a specific entity instance.
    /// </summary>
    [HttpGet("{entityName}/{entityId}")]
    public async Task<ActionResult<IEnumerable<AuditLogDto>>> GetEntityAuditLogs(
        string entityName,
        string entityId)
    {
        var logs = await context.AuditLogs
            .Where(a => a.EntityName == entityName && a.EntityId == entityId)
            .OrderByDescending(a => a.Timestamp)
            .Select(a => new AuditLogDto
            {
                Id = a.Id,
                Timestamp = a.Timestamp,
                Actor = a.Actor,
                Action = a.Action,
                EntityName = a.EntityName,
                EntityId = a.EntityId,
                Details = a.Details
            })
            .ToListAsync();

        return Ok(logs);
    }

    /// <summary>
    /// Verify audit log integrity for a specific entity instance.
    /// </summary>
    [HttpGet("verify-integrity/{entityName}/{entityId}")]
    public async Task<ActionResult<AuditLogVerificationResult>> VerifyEntityIntegrity(
        string entityName,
        string entityId)
    {
        logger.LogInformation(
            "Starting audit log integrity verification for {EntityName}:{EntityId}",
            entityName, entityId);

        var result = await auditLogger.VerifyEntityAuditLogIntegrityAsync(entityName, entityId);

        if (result.IsValid)
        {
            logger.LogInformation(
                "Audit log integrity verification passed for {EntityName}:{EntityId} - {TotalRecords} records checked",
                entityName, entityId, result.TotalRecordsChecked);
        }
        else
        {
            logger.LogWarning(
                "Audit log integrity verification FAILED for {EntityName}:{EntityId} - {InvalidCount} violations found",
                entityName, entityId, result.InvalidRecordsCount);
        }

        return Ok(result);
    }
}
