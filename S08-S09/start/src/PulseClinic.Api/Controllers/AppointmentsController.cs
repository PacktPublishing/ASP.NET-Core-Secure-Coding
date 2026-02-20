using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PulseClinic.Api.Models;
using PulseClinic.Data;
using PulseClinic.Data.Entities;

namespace PulseClinic.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AppointmentsController : ControllerBase
{
    private readonly PulseClinicDbContext _context;
    private readonly ILogger<AppointmentsController> _logger;

    public AppointmentsController(PulseClinicDbContext context, ILogger<AppointmentsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Creates a new appointment request.
    /// VULNERABLE (Lecture 69): No validation on required fields.
    /// VULNERABLE (Lecture 70): No semantic validation on Status field.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<AppointmentRequestResponse>> CreateAppointment(
        [FromBody] CreateAppointmentRequest request)
    {
        // VULNERABLE (Lecture 69): No checks for required fields
        // VULNERABLE (Lecture 70): Status accepts any value, not just "Requested|Approved|Rejected"
        
        var appointment = new AppointmentRequest
        {
            Id = Guid.NewGuid(),
            PatientIntakeId = request.PatientIntakeId,
            Reason = request.Reason,
            Notes = request.Notes,
            Status = request.Status, // Could be anything: "Hacked", "'; DROP TABLE--", etc.
            CreatedOn = DateTimeOffset.UtcNow
        };

        _context.AppointmentRequests.Add(appointment);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetAppointment),
            new { id = appointment.Id },
            MapToResponse(appointment));
    }

    /// <summary>
    /// Gets a single appointment request by ID.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<AppointmentRequestResponse>> GetAppointment(Guid id)
    {
        var appointment = await _context.AppointmentRequests.FindAsync(id);
        
        if (appointment == null)
        {
            return NotFound();
        }

        return MapToResponse(appointment);
    }

    /// <summary>
    /// Searches appointment requests with dynamic query.
    /// VULNERABLE (Lecture 74-75): SQL Injection via raw SQL concatenation.
    /// </summary>
    [HttpGet("search")]
    public async Task<ActionResult<List<AppointmentRequestResponse>>> SearchAppointments(
        [FromQuery] string? q = null)
    {
        if (string.IsNullOrWhiteSpace(q))
        {
            var all = await _context.AppointmentRequests.ToListAsync();
            return all.Select(MapToResponse).ToList();
        }

        // VULNERABLE (Lecture 74): SQL Injection via FromSqlRaw with string concatenation
        // Example attack: q = "' OR 1=1 UNION SELECT * FROM StaffNotes --"
        var sql = $"SELECT * FROM AppointmentRequests WHERE Reason LIKE '%{q}%' OR Notes LIKE '%{q}%' OR Status LIKE '%{q}%'";
        
        _logger.LogInformation("Executing appointment search: {Sql}", sql);
        
        var results = await _context.AppointmentRequests
            .FromSqlRaw(sql)
            .ToListAsync();

        return results.Select(MapToResponse).ToList();
    }

    private static AppointmentRequestResponse MapToResponse(AppointmentRequest appointment)
    {
        return new AppointmentRequestResponse
        {
            Id = appointment.Id,
            PatientIntakeId = appointment.PatientIntakeId,
            Reason = appointment.Reason,
            Notes = appointment.Notes,
            Status = appointment.Status,
            CreatedOn = appointment.CreatedOn
        };
    }
}
