using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PulseClinic.Api.Models;
using PulseClinic.Data;
using PulseClinic.Data.Entities;

namespace PulseClinic.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IntakesController : ControllerBase
{
    private readonly PulseClinicDbContext _context;
    private readonly ILogger<IntakesController> _logger;

    public IntakesController(PulseClinicDbContext context, ILogger<IntakesController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Creates a new patient intake record.
    /// VULNERABLE (Lecture 69): No model validation - accepts invalid data.
    /// VULNERABLE (Lecture 70): No semantic validation on dates.
    /// VULNERABLE (Lecture 71): ReDoS risk in phone validation.
    /// VULNERABLE (Lecture 72): No length limits enforced.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<PatientIntakeResponse>> CreateIntake(
        [FromBody] CreatePatientIntakeRequest request)
    {
        // VULNERABLE (Lecture 69): No validation checks before processing
        // Should check: !string.IsNullOrWhiteSpace(FullName), valid email format, etc.
        
        // VULNERABLE (Lecture 71): Calling ReDoS-prone validation
        // This could hang the server with crafted input like: "+1-555-((((((((((((((((((((("
        if (!string.IsNullOrWhiteSpace(request.Phone))
        {
            _ = request.IsPhoneValid(); // Not even checking the result!
        }

        var intake = new PatientIntake
        {
            Id = Guid.NewGuid(),
            FullName = request.FullName,
            Email = request.Email,
            DateOfBirth = request.DateOfBirth,
            Phone = request.Phone,
            Allergies = request.Allergies,
            Symptoms = request.Symptoms,
            PreferredVisitDate = request.PreferredVisitDate,
            CreatedOn = DateTimeOffset.UtcNow
        };

        _context.PatientIntakes.Add(intake);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetIntake),
            new { id = intake.Id },
            MapToResponse(intake));
    }

    /// <summary>
    /// Gets a single patient intake by ID.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<PatientIntakeResponse>> GetIntake(Guid id)
    {
        var intake = await _context.PatientIntakes.FindAsync(id);
        
        if (intake == null)
        {
            return NotFound();
        }

        return MapToResponse(intake);
    }

    /// <summary>
    /// Searches patient intakes with dynamic query.
    /// VULNERABLE (Lecture 74-75): SQL Injection via raw SQL concatenation.
    /// VULNERABLE (Lecture 75): Unsafe dynamic ORDER BY clause.
    /// VULNERABLE (Lecture 76): Error messages leak internal details.
    /// </summary>
    [HttpGet("search")]
    public async Task<ActionResult<List<PatientIntakeResponse>>> SearchIntakes(
        [FromQuery] string? q = null,
        [FromQuery] string? sort = null)
    {
        try
        {
            List<PatientIntake> results;

            if (string.IsNullOrWhiteSpace(q))
            {
                // No search term - return all
                results = await _context.PatientIntakes.ToListAsync();
            }
            else
            {
                // VULNERABLE (Lecture 74): SQL Injection via FromSqlRaw with string concatenation
                // Example attack: q = "' OR '1'='1'; DROP TABLE PatientIntakes; --"
                var sql = $"SELECT * FROM PatientIntakes WHERE FullName LIKE '%{q}%' OR Email LIKE '%{q}%' OR Symptoms LIKE '%{q}%'";
                
                _logger.LogInformation("Executing search query: {Sql}", sql);
                
                results = await _context.PatientIntakes
                    .FromSqlRaw(sql)
                    .ToListAsync();
            }

            // VULNERABLE (Lecture 75): Unsafe dynamic ORDER BY - no allowlist
            // Example attack: sort = "FullName; DROP TABLE PatientIntakes; --"
            if (!string.IsNullOrWhiteSpace(sort))
            {
                var orderBySql = $"SELECT * FROM PatientIntakes ORDER BY {sort}";
                
                _logger.LogInformation("Executing sort query: {Sql}", orderBySql);
                
                results = await _context.PatientIntakes
                    .FromSqlRaw(orderBySql)
                    .ToListAsync();
            }

            return results.Select(MapToResponse).ToList();
        }
        catch (Exception ex)
        {
            // VULNERABLE (Lecture 76): Error messages expose internal implementation details
            _logger.LogError(ex, "Search failed");
            
            return BadRequest(new
            {
                error = "Search failed",
                details = ex.ToString(), // Exposes stack trace, connection strings, etc.
                query = q,
                sort = sort
            });
        }
    }

    private static PatientIntakeResponse MapToResponse(PatientIntake intake)
    {
        return new PatientIntakeResponse
        {
            Id = intake.Id,
            FullName = intake.FullName,
            Email = intake.Email,
            DateOfBirth = intake.DateOfBirth,
            Phone = intake.Phone,
            Allergies = intake.Allergies,
            Symptoms = intake.Symptoms,
            PreferredVisitDate = intake.PreferredVisitDate,
            CreatedOn = intake.CreatedOn
        };
    }
}
