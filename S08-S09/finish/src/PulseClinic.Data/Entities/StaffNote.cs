namespace PulseClinic.Data.Entities;

/// <summary>
/// Represents a staff note about a patient, potentially containing clinical observations.
/// </summary>
public class StaffNote
{
    public Guid Id { get; set; }
    
    public Guid PatientIntakeId { get; set; }
    
    // VULNERABLE (Lecture 69): No validation on required fields
    public string Author { get; set; } = string.Empty;
    
    // VULNERABLE (Lecture 73, 74): Stored XSS - content rendered without encoding
    // The preview endpoint will render this as HTML without sanitization
    public string Body { get; set; } = string.Empty;
    
    public DateTimeOffset CreatedOn { get; set; }
    
    // Navigation property
    public PatientIntake PatientIntake { get; set; } = null!;
}
