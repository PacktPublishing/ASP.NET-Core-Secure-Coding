namespace PulseClinic.Api.Models;

/// <summary>
/// Request model for creating a staff note.
/// </summary>
public class CreateStaffNoteRequest
{
    // VULNERABLE (Lecture 69): No [Required] attribute
    public Guid PatientIntakeId { get; set; }
    
    // VULNERABLE (Lecture 69): No validation on required fields
    public string Author { get; set; } = string.Empty;
    
    // VULNERABLE (Lecture 73, 74): No length limits or XSS prevention
    // This content will be rendered as HTML in the preview endpoint
    // Example attack: Body = "<script>alert('XSS')</script>"
    public string Body { get; set; } = string.Empty;
}

/// <summary>
/// Response model for staff notes.
/// </summary>
public class StaffNoteResponse
{
    public Guid Id { get; set; }
    public Guid PatientIntakeId { get; set; }
    public string Author { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public DateTimeOffset CreatedOn { get; set; }
}
