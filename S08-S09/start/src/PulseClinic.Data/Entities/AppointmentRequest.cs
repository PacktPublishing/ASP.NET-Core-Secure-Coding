namespace PulseClinic.Data.Entities;

/// <summary>
/// Represents an appointment request submitted by or for a patient.
/// </summary>
public class AppointmentRequest
{
    public Guid Id { get; set; }
    
    public Guid PatientIntakeId { get; set; }
    
    // VULNERABLE (Lecture 69): No validation on required fields
    public string Reason { get; set; } = string.Empty;
    
    // VULNERABLE (Lecture 72, 73): No length limits, can contain XSS payloads
    public string Notes { get; set; } = string.Empty;
    
    // VULNERABLE (Lecture 70): No semantic validation - accepts any string value
    // Should be restricted to "Requested", "Approved", "Rejected"
    public string Status { get; set; } = "Requested";
    
    public DateTimeOffset CreatedOn { get; set; }
    
    // Navigation property
    public PatientIntake PatientIntake { get; set; } = null!;
}
