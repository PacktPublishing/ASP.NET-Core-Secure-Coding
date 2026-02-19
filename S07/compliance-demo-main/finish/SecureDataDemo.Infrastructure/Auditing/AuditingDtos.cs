using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace SecureDataDemo.Infrastructure.Auditing;

/// <summary>
/// Safe customer audit data with hashed sensitive fields.
/// </summary>
public class CustomerAuditDto
{
    public int CustomerId { get; set; }
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public bool IsAnonymized { get; set; }
    public DateTime CreatedOn { get; set; }

    /// <summary>
    /// Cryptographic fingerprint of sensitive fields for change detection.
    /// Contains SHA-256 hashes, not actual values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public SensitiveDataFingerprint? SensitiveDataFingerprint { get; set; }
}

/// <summary>
/// Hashes of sensitive customer fields for tamper detection without exposing PII.
/// </summary>
public class SensitiveDataFingerprint
{
    /// <summary>SHA-256 hash of email address</summary>
    public string EmailHash { get; set; } = string.Empty;

    /// <summary>SHA-256 hash of phone number (null if not set)</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PhoneHash { get; set; }

    /// <summary>SHA-256 hash of national ID (null if not set)</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? NationalIdHash { get; set; }

    /// <summary>SHA-256 hash of address line 1 (null if not set)</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AddressHash { get; set; }
}

/// <summary>
/// Safe order audit data (no PII or payment details).
/// </summary>
public class OrderAuditDto
{
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public bool HasPaymentDetail { get; set; }
    public bool HasNotes { get; set; }
    public DateTime CreatedOn { get; set; }

    /// <summary>SHA-256 hash of notes field (if present) for change detection</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? NotesHash { get; set; }
}

/// <summary>
/// Safe payment audit data with token hash (never includes actual token).
/// </summary>
public class PaymentAuditDto
{
    public int OrderId { get; set; }
    public string CardLast4 { get; set; } = string.Empty;
    public string CardHolderName { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = "Card";

    /// <summary>
    /// SHA-256 hash of card token for change detection.
    /// The actual token is NEVER logged.
    /// </summary>
    public string CardTokenHash { get; set; } = string.Empty;
}

/// <summary>
/// Result of audit log integrity verification.
/// </summary>
public class AuditLogVerificationResult
{
    public bool IsValid { get; set; }
    public int TotalRecordsChecked { get; set; }
    public int InvalidRecordsCount { get; set; }
    public List<string> IntegrityViolations { get; set; } = new();
    public DateTime VerificationTimestamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Summary of verification by entity type and ID.
    /// Key format: "EntityName:EntityId" (e.g., "Customer:123")
    /// </summary>
    public Dictionary<string, EntityVerificationSummary> EntitySummaries { get; set; } = new();
}

/// <summary>
/// Verification summary for a specific entity instance.
/// </summary>
public class EntityVerificationSummary
{
    public string EntityName { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public int RecordsChecked { get; set; }
    public bool IsValid { get; set; }
    public List<string> Violations { get; set; } = new();
}