namespace SecureDataDemo.Infrastructure.Entities;

/// <summary>
/// Represents payment information for an order.
/// One-to-one relationship with Order.
/// </summary>
public class PaymentDetail
{
    public int Id { get; set; }
    public int OrderId { get; set; }

    // TODO: Payment information is extremely sensitive (PCI-DSS requirements apply).
    // CardToken should be encrypted using ASP.NET Core Data Protection APIs or AES.
    // SECURITY RISK: Currently stored in plaintext!
    public string CardHolderName { get; set; } = string.Empty;

    // Note: We only store last 4 digits for display purposes (this is acceptable)
    public string CardNumberLast4 { get; set; } = string.Empty;

    // TODO: CRITICAL - CardToken must be encrypted!
    // This represents a tokenized version of the card, but it's still sensitive.
    // We will implement encryption using Data Protection APIs in later lectures.
    public string CardToken { get; set; } = string.Empty;

    // TODO: Billing email is PII and should be protected.
    public string BillingEmail { get; set; } = string.Empty;

    // Navigation property
    public Order Order { get; set; } = null!;
}
