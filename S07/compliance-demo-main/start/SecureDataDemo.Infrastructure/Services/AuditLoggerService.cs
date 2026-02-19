using System.Text.Json;
using SecureDataDemo.Infrastructure.Data;
using SecureDataDemo.Infrastructure.Entities;

namespace SecureDataDemo.Infrastructure.Services;

/// <summary>
/// Audit logger implementation - INTENTIONALLY INSECURE for teaching purposes.
/// This implementation has several security problems that will be fixed in lectures.
/// </summary>
public class AuditLoggerService : IAuditLogger
{
    private readonly SecureDataDbContext _context;

    public AuditLoggerService(SecureDataDbContext context)
    {
        _context = context;
    }

    public async Task LogAsync(string actor, string action, string entityName, string entityId, object? entityData = null)
    {
        // TODO: SECURITY ISSUE - Currently serializing entire entity including PII!
        // In the "Secure Logging and Auditing Principles" lecture, we will:
        // 1. Create a sanitized version that excludes sensitive fields
        // 2. Mask or redact PII (e.g., show only last 4 digits of NationalId)
        // 3. Never log payment tokens, passwords, or other secrets
        
        var details = entityData != null 
            ? JsonSerializer.Serialize(entityData) 
            : string.Empty;

        var auditLog = new AuditLog
        {
            Timestamp = DateTime.UtcNow,
            Actor = actor,
            Action = action,
            EntityName = entityName,
            EntityId = entityId,
            Details = details
            // TODO: Hash and PreviousHash will be computed in "Building Audit Trails and Tamper-Proof Logs" lecture
        };

        _context.AuditLogs.Add(auditLog);
        await _context.SaveChangesAsync();
    }

    public async Task LogCustomerActionAsync(string action, Customer customer)
    {
        // TODO: PROBLEM - This logs the entire customer object including:
        // - NationalId (highly sensitive)
        // - Phone number
        // - Full address
        // We will fix this to only log non-sensitive identifying information.
        
        await LogAsync(
            actor: "System", // TODO: Replace with actual authenticated user
            action: action,
            entityName: "Customer",
            entityId: customer.Id.ToString(),
            entityData: customer // SECURITY RISK: Full customer data in audit log!
        );
    }

    public async Task LogOrderActionAsync(string action, Order order)
    {
        // TODO: PROBLEM - This might include payment details via navigation properties!
        // We need to be very careful about what we serialize.
        // Should only log: OrderNumber, TotalAmount, CustomerId
        // Should NOT log: Notes (might contain PII), Payment details
        
        await LogAsync(
            actor: "System", // TODO: Replace with actual authenticated user
            action: action,
            entityName: "Order",
            entityId: order.Id.ToString(),
            entityData: order // SECURITY RISK: Might include sensitive data!
        );
    }

    // TODO: Add method to compute tamper-proof hash chain
    // This will be implemented in "Building Audit Trails and Tamper-Proof Logs" lecture:
    // 
    // private string ComputeHash(AuditLog log, string? previousHash)
    // {
    //     // Concatenate: Timestamp + Actor + Action + EntityName + EntityId + Details + PreviousHash
    //     // Compute SHA-256 hash
    //     // Return hex string
    // }
}
