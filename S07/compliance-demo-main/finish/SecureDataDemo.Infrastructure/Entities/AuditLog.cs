namespace SecureDataDemo.Infrastructure.Entities;

/// <summary>
/// Represents an audit log entry for tracking system actions.
/// Used for compliance and security monitoring.
/// </summary>
public class AuditLog
{
    public int Id { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    // TODO: In a real system, this would be the authenticated user ID.
    // For now, we're using a simple string. Consider integrating with ASP.NET Core Identity.
    public string Actor { get; set; } = "System";

    public string Action { get; set; } = string.Empty; // e.g., "CreateCustomer", "UpdateOrder"
    public string EntityName { get; set; } = string.Empty; // e.g., "Customer", "Order"
    public string EntityId { get; set; } = string.Empty;

    // TODO: SECURITY CONCERN - Currently storing full entity snapshots as JSON.
    // This can leak PII into audit logs!
    // We will refactor this to only log non-sensitive fields or masked data.
    public string Details { get; set; } = string.Empty;

    // TODO: Implement tamper-proof audit trails using cryptographic hashing.
    // These fields will be used to create a blockchain-style chain of audit records
    // where each record's hash includes the previous record's hash.
    // This allows detection of any tampering with historical audit data.
    public string? Hash { get; set; }
    public string? PreviousHash { get; set; }
}
