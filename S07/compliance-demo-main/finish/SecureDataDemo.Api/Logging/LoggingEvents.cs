namespace SecureDataDemo.Api.Logging;

/// <summary>
/// Logging event IDs and constants for structured logging.
/// </summary>
public static class LoggingEvents
{
    // Customer events
    public const int CustomerCreated = 1001;
    public const int CustomerRetrieved = 1002;
    public const int CustomerUpdated = 1003;
    public const int CustomerDeleted = 1004;

    // Order events
    public const int OrderCreated = 2001;
    public const int OrderRetrieved = 2002;
    public const int OrderUpdated = 2003;
    public const int OrderCancelled = 2004;

    // Payment events
    public const int PaymentProcessed = 3001;
    public const int PaymentFailed = 3002;

    // Audit events
    public const int AuditLogCreated = 4001;
    public const int AuditLogRetrieved = 4002;

    // TODO: Use structured logging with safe, non-PII fields only.
    // 
    // Current problems with our logging:
    // 1. We're using {@Customer} and {@Order} which logs ALL properties
    // 2. This includes PII like NationalId, payment tokens, etc.
    // 3. Logs might be stored in unsecured locations or sent to third-party services
    // 
    // Best practices we'll implement:
    // 1. Only log identifiers (IDs) and non-sensitive fields
    // 2. Create custom log message templates
    // 3. Use log scopes for correlation without exposing PII
    // 4. Implement a custom ILogger wrapper that automatically sanitizes
    // 
    // Example of GOOD logging:
    //   _logger.LogInformation(CustomerCreated, 
    //       "Customer created: CustomerId={CustomerId}, Email={Email}", 
    //       customerId, MaskEmail(email));
    // 
    // Example of BAD logging (what we're doing now):
    //   _logger.LogInformation("Customer created: {@Customer}", customer);
}

/// <summary>
/// Extension methods for secure logging.
/// </summary>
public static class LoggingExtensions
{
    // TODO: Implement secure logging extension methods
    // 

    /// <summary>
    /// Log customer action with safe, structured fields only.
    /// </summary>
    public static void LogCustomerAction(
        this ILogger logger,
        int eventId,
        string message,
        int customerId,
        string? email = null)
    {
        logger.LogInformation(eventId,
            message + " CustomerId={CustomerId}, Email={Email}",
            customerId,
            email != null ? MaskEmail(email) : "N/A");
    }

    /// <summary>
    /// Log order action with safe, structured fields only.
    /// </summary>
    public static void LogOrderAction(
        this ILogger logger,
        int eventId,
        string message,
        int orderId,
        string orderNumber,
        int customerId,
        decimal totalAmount)
    {
        logger.LogInformation(eventId,
            message + " OrderId={OrderId}, OrderNumber={OrderNumber}, CustomerId={CustomerId}, TotalAmount={TotalAmount}",
            orderId, orderNumber, customerId, totalAmount);
    }

    /// <summary>
    /// Log payment processing with safe fields only (never log tokens).
    /// </summary>
    public static void LogPaymentAction(
        this ILogger logger,
        int eventId,
        string message,
        int orderId,
        string cardLast4)
    {
        logger.LogInformation(eventId,
            message + " OrderId={OrderId}, CardLast4={CardLast4}",
            orderId, cardLast4);
    }

    /// <summary>
    /// Mask email address for logging (show first character and domain only).
    /// Example: "john.doe@example.com" -> "j***@example.com"
    /// </summary>
    public static string MaskEmail(string email)
    {
        if (string.IsNullOrEmpty(email) || !email.Contains('@'))
            return "***";

        var parts = email.Split('@');
        var localPart = parts[0];
        var domain = parts[1];

        return localPart.Length > 0
            ? $"{localPart[0]}***@{domain}"
            : $"***@{domain}";
    }
}
