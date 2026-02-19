using SecureDataDemo.Infrastructure.Auditing;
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
    Task LogAsync(string actor, string action, string entityName, string entityId, string? details = null);

    /// <summary>
    /// Log a customer-related action.
    /// </summary>
    Task LogCustomerActionAsync(string action, Customer customer);

    /// <summary>
    /// Log an order-related action.
    /// </summary>
    Task LogOrderActionAsync(string action, Order order);

    /// <summary>
    /// Asynchronously logs a payment-related action with the specified details.
    /// </summary>
    /// <param name="action">The name of the payment action to log. Cannot be null or empty.</param>
    /// <param name="paymentDetail">An object containing details about the payment associated with the action. Cannot be null.</param>
    /// <returns>A task that represents the asynchronous logging operation.</returns>
    Task LogPaymentActionAsync(string action, PaymentDetail paymentDetail);

    /// <summary>
    /// Verify audit log integrity for a specific entity type and record.
    /// This checks the hash chain for all audit entries related to a specific entity instance.
    /// </summary>
    /// <param name="entityName">Entity type (e.g., "Customer", "Order")</param>
    /// <param name="entityId">Specific entity ID</param>
    Task<AuditLogVerificationResult> VerifyEntityAuditLogIntegrityAsync(string entityName, string entityId);
}