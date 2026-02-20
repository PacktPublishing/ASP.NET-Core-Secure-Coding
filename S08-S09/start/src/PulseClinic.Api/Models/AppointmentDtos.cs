namespace PulseClinic.Api.Models;

/// <summary>
/// Request model for creating an appointment request.
/// </summary>
public class CreateAppointmentRequest
{
    // VULNERABLE (Lecture 69): No [Required] attribute
    public Guid PatientIntakeId { get; set; }
    
    // VULNERABLE (Lecture 69): No validation on required fields
    public string Reason { get; set; } = string.Empty;
    
    // VULNERABLE (Lecture 72, 73): No length limits, can contain XSS payloads
    public string Notes { get; set; } = string.Empty;
    
    // VULNERABLE (Lecture 70): No semantic validation - accepts any string value
    // Should be restricted to "Requested", "Approved", "Rejected" but isn't
    // Example attack: Status = "'; DROP TABLE AppointmentRequests; --"
    public string Status { get; set; } = "Requested";
}

/// <summary>
/// Response model for appointment requests.
/// </summary>
public class AppointmentRequestResponse
{
    public Guid Id { get; set; }
    public Guid PatientIntakeId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTimeOffset CreatedOn { get; set; }
}
