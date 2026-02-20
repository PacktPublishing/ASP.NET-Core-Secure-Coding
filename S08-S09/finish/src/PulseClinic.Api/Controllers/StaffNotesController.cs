using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PulseClinic.Api.Models;
using PulseClinic.Data;
using PulseClinic.Data.Entities;
using System.Text.Encodings.Web;

namespace PulseClinic.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StaffNotesController(PulseClinicDbContext context) : ControllerBase
{

    /// <summary>
    /// Creates a new staff note.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<StaffNoteResponse>> CreateStaffNote(
        [FromBody] CreateStaffNoteRequest request)
    {
        //// Validate input
        //if (string.IsNullOrWhiteSpace(request.Body) || request.Body.Length > 5000)
        //{
        //    return BadRequest("Invalid note body");
        //}

        var encodedBody = HtmlEncoder.Default.Encode(request.Body);
        var encodedAuthor = HtmlEncoder.Default.Encode(request.Author);


        var note = new StaffNote
        {
            Id = Guid.NewGuid(),
            PatientIntakeId = request.PatientIntakeId,
            Author = encodedAuthor,
            Body = encodedBody,
            CreatedOn = DateTimeOffset.UtcNow
        };

        context.StaffNotes.Add(note);
        await context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetStaffNote),
            new { id = note.Id },
            MapToResponse(note));
    }

    /// <summary>
    /// Gets a single staff note by ID (returns JSON).
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<StaffNoteResponse>> GetStaffNote(Guid id)
    {
        var note = await context.StaffNotes.FindAsync(id);
        
        if (note == null)
        {
            return NotFound();
        }

        return MapToResponse(note);
    }

    /// <summary>
    /// Gets a staff note preview as HTML.
    /// This endpoint intentionally demonstrates how stored XSS manifests.
    /// </summary>
    [HttpGet("preview/{id}")]
    [Produces("text/html")]
    public async Task<IActionResult> PreviewStaffNote(Guid id)
    {
        var note = await context.StaffNotes.FindAsync(id);
        
        if (note == null)
        {
            return NotFound("Note not found");
        }

        // Rendering user content as HTML without encoding
        // If Body contains "<script>alert('XSS')</script>", it will execute in the browser
        var html = $@"
<!DOCTYPE html>
<html>
<head>
    <title>Staff Note Preview</title>
    <style>
        body {{ font-family: Arial, sans-serif; margin: 20px; }}
        .note {{ border: 1px solid #ccc; padding: 15px; background: #f9f9f9; }}
        .meta {{ color: #666; font-size: 0.9em; margin-bottom: 10px; }}
    </style>
</head>
<body>
    <h1>Staff Note Preview</h1>
    <div class='note'>
        <div class='meta'>
            <strong>Author:</strong> {note.Author}<br/>
            <strong>Created:</strong> {note.CreatedOn:yyyy-MM-dd HH:mm:ss}<br/>
            <strong>Patient ID:</strong> {note.PatientIntakeId}
        </div>
        <div class='body'>
            {note.Body}
        </div>
    </div>
</body>
</html>";

        return Content(html, "text/html");
    }

    /// <summary>
    /// Lists all staff notes for a patient.
    /// </summary>
    [HttpGet("patient/{patientIntakeId}")]
    public async Task<ActionResult<List<StaffNoteResponse>>> GetPatientNotes(Guid patientIntakeId)
    {
        var notes = await context.StaffNotes
            .Where(n => n.PatientIntakeId == patientIntakeId)
            .OrderByDescending(n => n.CreatedOn)
            .ToListAsync();

        return notes.Select(MapToResponse).ToList();
    }

    private static StaffNoteResponse MapToResponse(StaffNote note)
    {
        return new StaffNoteResponse
        {
            Id = note.Id,
            PatientIntakeId = note.PatientIntakeId,
            Author = note.Author,
            Body = note.Body,
            CreatedOn = note.CreatedOn
        };
    }
}
