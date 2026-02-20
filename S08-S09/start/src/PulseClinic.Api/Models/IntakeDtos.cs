using System.Text.RegularExpressions;

namespace PulseClinic.Api.Models;

/// <summary>
/// Request model for creating a patient intake record.
/// </summary>
public class CreatePatientIntakeRequest
{
    // VULNERABLE (Lecture 69): No [Required] attribute - accepts empty/null values
    public string FullName { get; set; } = string.Empty;
    
    // VULNERABLE (Lecture 70): No [EmailAddress] validation - accepts invalid email formats
    public string Email { get; set; } = string.Empty;
    
    // VULNERABLE (Lecture 70): No validation preventing future dates
    public DateOnly DateOfBirth { get; set; }
    
    // VULNERABLE (Lecture 71): ReDoS-prone regex pattern with catastrophic backtracking
    // Pattern: ^(\+\d{1,3})?[\s-]?(\(?\d{3}\)?[\s-]?)*\d{3}[\s-]?\d{4}$
    // This will be used without timeout in validation
    public string Phone { get; set; } = string.Empty;
    
    // VULNERABLE (Lecture 72): No [MaxLength] or [StringLength] validation
    public string Allergies { get; set; } = string.Empty;
    
    // VULNERABLE (Lecture 72, 73): No length limits, can contain XSS payloads
    public string Symptoms { get; set; } = string.Empty;
    
    // VULNERABLE (Lecture 70): No validation preventing past dates
    public DateOnly PreferredVisitDate { get; set; }
    
    /// <summary>
    /// VULNERABLE (Lecture 71): This method uses a ReDoS-prone regex without timeout.
    /// Crafted inputs can cause extreme CPU usage.
    /// Example attack: Phone = "+1-555-(((((((((((((((((((((((((((((((((("
    /// </summary>
    public bool IsPhoneValid()
    {
        if (string.IsNullOrWhiteSpace(Phone))
            return false;
            
        // VULNERABLE: Catastrophic backtracking pattern with no timeout
        var pattern = @"^(\+\d{1,3})?[\s-]?(\(?\d{3}\)?[\s-]?)*\d{3}[\s-]?\d{4}$";
        return Regex.IsMatch(Phone, pattern);
    }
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
