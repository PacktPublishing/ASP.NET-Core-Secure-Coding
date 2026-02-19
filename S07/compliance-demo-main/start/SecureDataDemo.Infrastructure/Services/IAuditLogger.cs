using SecureDataDemo.Infrastructure.Entities;

namespace SecureDataDemo.Infrastructure.Services;

/// <summary>
/// Interface for audit logging service.
/// Tracks important actions for compliance and security monitoring.
/// </summary>
public interface IAuditLogger
{
    /// <summary>
    /// Log an audit event.
    /// </summary>
    Task LogAsync(string actor, string action, string entityName, string entityId, object? entityData = null);

    /// <summary>
    /// Log a customer-related action.
    /// </summary>
    Task LogCustomerActionAsync(string action, Customer customer);

    /// <summary>
    /// Log an order-related action.
    /// </summary>
    Task LogOrderActionAsync(string action, Order order);
}
