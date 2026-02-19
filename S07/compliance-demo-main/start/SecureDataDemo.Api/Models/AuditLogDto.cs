namespace SecureDataDemo.Api.Models;

/// <summary>
/// DTO for audit log entries.
/// </summary>
public class AuditLogDto
{
    public int Id { get; set; }
    public DateTime Timestamp { get; set; }
    public string Actor { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string EntityName { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    
    // TODO: Consider whether to expose full Details in API responses
    // This might contain PII that shouldn't be broadly accessible
    public string Details { get; set; } = string.Empty;
}
