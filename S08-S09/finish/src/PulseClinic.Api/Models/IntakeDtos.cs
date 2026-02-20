using PulseClinic.Api.CustomValidations;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace PulseClinic.Api.Models;

/// <summary>
/// Request model for creating a patient intake record.
/// </summary>
public class CreatePatientIntakeRequest
{
    // VULNERABLE (Lecture 69): No [Required] attribute - accepts empty/null values
    [Required(ErrorMessage = "FullName is required.")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "FullName must be between 1 and 200 characters.")]
    public string FullName { get; set; } = string.Empty;

    // VULNERABLE (Lecture 70): No [EmailAddress] validation - accepts invalid email formats
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Email must be a valid email address.")]
    [StringLength(320, ErrorMessage = "Email cannot exceed 320 characters.")]
    public string Email { get; set; } = string.Empty;

    // VULNERABLE (Lecture 70): No validation preventing future dates
    [Required(ErrorMessage = "DateOfBirth is required.")]
    [PastDateOnly(ErrorMessage = "DateOfBirth must be a past date.")]
    public DateOnly DateOfBirth { get; set; }

    // VULNERABLE (Lecture 71): ReDoS-prone regex pattern with catastrophic backtracking
    // Pattern: ^(\+\d{1,3})?[\s-]?(\(?\d{3}\)?[\s-]?)*\d{3}[\s-]?\d{4}$
    // This will be used without timeout in validation
    [Required(ErrorMessage = "Phone is required.")]
    [SafePhone(ErrorMessage = "Phone has an invalid format.")]
    [StringLength(20, MinimumLength = 10, ErrorMessage = "Phone must be between 10 and 20 characters.")]
    public string Phone { get; set; } = string.Empty;

    // VULNERABLE (Lecture 72): No [MaxLength] or [StringLength] validation
    [StringLength(1000, ErrorMessage = "Allergies cannot exceed 1000 characters.")]
    public string Allergies { get; set; } = string.Empty;

    // VULNERABLE (Lecture 72, 73): No length limits, can contain XSS payloads
    [StringLength(2000, ErrorMessage = "Symptoms cannot exceed 2000 characters.")]
    public string Symptoms { get; set; } = string.Empty;

    // VULNERABLE (Lecture 70): No validation preventing past dates
    [Required(ErrorMessage = "PreferredVisitDate is required.")]
    [FutureDateOnly(AllowToday = true, ErrorMessage = "PreferredVisitDate must be today or a future date.")]
    public DateOnly PreferredVisitDate { get; set; }
}

/// <summary>
/// Response model for patient intake records.
/// </summary>
public class PatientIntakeResponse
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string Allergies { get; set; } = string.Empty;
    public string Symptoms { get; set; } = string.Empty;
    public DateOnly PreferredVisitDate { get; set; }
    public DateTimeOffset CreatedOn { get; set; }
}
