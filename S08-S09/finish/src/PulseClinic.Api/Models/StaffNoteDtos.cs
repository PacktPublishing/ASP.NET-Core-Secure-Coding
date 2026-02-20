using System.ComponentModel.DataAnnotations;

namespace PulseClinic.Api.Models;

/// <summary>
/// Request model for creating a staff note.
/// </summary>
public class CreateStaffNoteRequest
{
    [Required(ErrorMessage = "PatientIntakeId is required.")]
    public Guid PatientIntakeId { get; set; }

    [Required(ErrorMessage = "Author is required.")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "Author must be between 1 and 200 characters.")]
    public string Author { get; set; } = string.Empty;

    [Required(ErrorMessage = "Body is required.")]
    [StringLength(5000, MinimumLength = 1, ErrorMessage = "Body must be between 1 and 5000 characters.")]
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
