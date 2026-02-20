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
    /// FIXED: Removed vulnerable ReDoS check - validation now handled by model validation attributes.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<PatientIntakeResponse>> CreateIntake(
        [FromBody] CreatePatientIntakeRequest request)
    {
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
    /// FIXED: SQL Injection in ORDER BY clause.
    /// </summary>
    [HttpGet("searchSqlSafe")]
    public async Task<ActionResult<List<PatientIntakeResponse>>> SearchIntakesSqlSafe(
    [FromQuery] string? q = null,
    [FromQuery] string? sort = null)
    {
        try
        {
            var like = string.IsNullOrWhiteSpace(q) ? null : $"%{q.Trim()}%";
            var orderByColumn = sort?.Trim().ToLowerInvariant() switch
            {
                "fullname" => "FullName",
                "email" => "Email",
                "createdon" => "CreatedOn",
                _ => "FullName"
            };

            List<PatientIntake> results;

            if (string.IsNullOrWhiteSpace(like))
            {
                results = await _context.PatientIntakes
                    .FromSqlRaw($"SELECT * FROM PatientIntakes ORDER BY {orderByColumn}")
                    .AsNoTracking()
                    .ToListAsync();
            }
            else
            {
                results = await _context.PatientIntakes
                    .FromSqlInterpolated(
                        $@"SELECT * FROM PatientIntakes WHERE FullName LIKE {like} 
                            OR Email LIKE {like} OR Symptoms LIKE {like} ORDER BY {orderByColumn}")
                    .AsNoTracking()
                    .ToListAsync();
            }

            return results.Select(MapToResponse).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Search failed");
            return Problem(detail: null, title: "Search failed", statusCode: StatusCodes.Status400BadRequest);
        }
    }

    /// <summary>
    /// Searches patient intakes with dynamic query.
    /// </summary>
    [HttpGet("search")]
    public async Task<ActionResult<List<PatientIntakeResponse>>> SearchIntakes(
    [FromQuery] string? q = null,
    [FromQuery] string? sort = null)
    {
        try
        {
            IQueryable<PatientIntake> query = _context.PatientIntakes.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                query = query.Where(x =>
                    EF.Functions.Like(x.FullName, $"%{term}%") ||
                    EF.Functions.Like(x.Email, $"%{term}%") ||
                    EF.Functions.Like(x.Symptoms, $"%{term}%"));
            }

            if (!string.IsNullOrWhiteSpace(sort))
            {
                switch (sort.Trim().ToLowerInvariant())
                {
                    case "fullname":
                        query = query.OrderBy(x => x.FullName);
                        break;
                    case "email":
                        query = query.OrderBy(x => x.Email);
                        break;
                    case "createdon":
                        query = query.OrderByDescending(x => x.CreatedOn);
                        break;
                    default:
                        query = query.OrderBy(x => x.FullName);
                        break;
                }
            }
            else
            {
                query = query.OrderBy(x => x.FullName);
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
