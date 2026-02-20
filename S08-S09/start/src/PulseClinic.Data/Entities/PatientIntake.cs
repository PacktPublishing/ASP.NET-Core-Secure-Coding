namespace PulseClinic.Data.Entities;

/// <summary>
/// Represents a patient intake record with personal information and medical details.
/// </summary>
public class PatientIntake
{
    public Guid Id { get; set; }
    
    // VULNERABLE (Lecture 69): No validation on required fields
    public string FullName { get; set; } = string.Empty;
    
    // VULNERABLE (Lecture 70): No email format validation
    public string Email { get; set; } = string.Empty;
    
    // VULNERABLE (Lecture 70): No validation preventing future dates
    public DateOnly DateOfBirth { get; set; }
    
    // VULNERABLE (Lecture 71): ReDoS-prone regex pattern used in validation (see DTO)
    public string Phone { get; set; } = string.Empty;
    
    // VULNERABLE (Lecture 72): No length limits enforced
    public string Allergies { get; set; } = string.Empty;
    
    // VULNERABLE (Lecture 72, 73): No length limits, can contain XSS payloads
    public string Symptoms { get; set; } = string.Empty;
    
    // VULNERABLE (Lecture 70): No validation preventing past dates
    public DateOnly PreferredVisitDate { get; set; }
    
    public DateTimeOffset CreatedOn { get; set; }
    
    // Navigation properties
    public ICollection<AppointmentRequest> AppointmentRequests { get; set; } = new List<AppointmentRequest>();
    public ICollection<StaffNote> StaffNotes { get; set; } = new List<StaffNote>();
    public ICollection<UploadedFile> UploadedFiles { get; set; } = new List<UploadedFile>();
}
