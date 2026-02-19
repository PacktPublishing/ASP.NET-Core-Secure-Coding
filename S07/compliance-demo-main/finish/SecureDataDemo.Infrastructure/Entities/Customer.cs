using SecureDataDemo.Infrastructure.Attributes;

namespace SecureDataDemo.Infrastructure.Entities;

/// <summary>
/// Represents a customer in the system.
/// </summary>
public class Customer
{
    public int Id { get; set; }

    // TODO: This property contains sensitive PII (Personally Identifiable Information) 
    // and should NOT be stored in plaintext in a real system. 
    // We will add encryption in the Data Security section.
    public string FullName { get; set; } = string.Empty;

    // TODO: Email is PII and should be protected. 
    // Consider encryption at rest or field-level encryption.
    [Sensitive(DataClassification = DataClassification.Sensitive, Comment = "Email is PII - consider encrypting at rest.")]
    public string Email { get; set; } = string.Empty;

    // TODO: Phone number is PII and should be protected.
    [Sensitive(DataClassification = DataClassification.Sensitive, Comment = "Phone is PII - consider masking/encrypting.")]
    public string? PhoneNumber { get; set; }

    // TODO: National ID is HIGHLY SENSITIVE and must be encrypted at rest.
    // This will be one of our primary examples for implementing AES encryption.
    // SECURITY RISK: Currently stored in plaintext!
    [Sensitive(DataClassification = DataClassification.HighlySensitive, Comment = "NationalId is highly sensitive - must be encrypted at rest and masked in responses.")]
    public string? NationalId { get; set; }

    // TODO: Address data is PII under GDPR and CCPA.
    [Sensitive(DataClassification = DataClassification.Sensitive, Comment = "Address data is PII.")]
    public string? AddressLine1 { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }

    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public DateTime LastUpdatedOn { get; set; } = DateTime.UtcNow;

    // TODO: Add these fields to support GDPR "Right to be Forgotten" compliance.
    // We will implement anonymization logic in the Compliance Essentials lecture.
    public bool IsAnonymized { get; set; }
    public DateTime? DeletedOn { get; set; }

    // Navigation property
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
