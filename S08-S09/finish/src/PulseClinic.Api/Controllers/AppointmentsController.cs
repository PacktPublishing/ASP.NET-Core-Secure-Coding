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
    /// Searches appointment requests with parameterized query.
    /// FIXED: SQL Injection vulnerability by using parameterized queries.
    /// </summary>
    [HttpGet("search")]
    public async Task<ActionResult<List<AppointmentRequestResponse>>> SearchAppointments(
        [FromQuery] string? q = null)
    {
        try
        {
            IQueryable<AppointmentRequest> query = _context.AppointmentRequests.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                _logger.LogInformation("Performing appointment search");
                
                query = query.Where(a =>
                    EF.Functions.Like(a.Reason, $"%{term}%") ||
                    EF.Functions.Like(a.Notes, $"%{term}%") ||
                    EF.Functions.Like(a.Status, $"%{term}%"));
            }

            var results = await query.ToListAsync();
            return results.Select(MapToResponse).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Search failed");
            return Problem(detail: null, title: "Search failed", statusCode: StatusCodes.Status400BadRequest);
        }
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
