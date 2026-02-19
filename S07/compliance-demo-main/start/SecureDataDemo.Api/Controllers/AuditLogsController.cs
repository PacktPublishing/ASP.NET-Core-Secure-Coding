using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureDataDemo.Api.Models;
using SecureDataDemo.Infrastructure.Data;

namespace SecureDataDemo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuditLogsController : ControllerBase
{
    private readonly SecureDataDbContext _context;
    private readonly ILogger<AuditLogsController> _logger;

    public AuditLogsController(SecureDataDbContext context, ILogger<AuditLogsController> logger)
    {
        _context = context;
        _logger = logger;
    }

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

        var logs = await _context.AuditLogs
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
}
