using System.ComponentModel.DataAnnotations;

namespace PulseClinic.Api.Models;

/// <summary>
/// Request model for creating an appointment request.
/// </summary>
public class CreateAppointmentRequest
{
    [Required(ErrorMessage = "PatientIntakeId is required.")]
    public Guid PatientIntakeId { get; set; }

    [Required(ErrorMessage = "Reason is required.")]
    [StringLength(500, MinimumLength = 1, ErrorMessage = "Reason must be between 1 and 500 characters.")]
    public string Reason { get; set; } = string.Empty;
    
    [StringLength(1000, ErrorMessage = "Notes cannot exceed 1000 characters.")]
    public string Notes { get; set; } = string.Empty;

    [Required(ErrorMessage = "Status is required.")]
    [AllowedValues("Requested", "Approved", "Rejected", ErrorMessage = "Status must be one of: Requested, Approved, Rejected")]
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
