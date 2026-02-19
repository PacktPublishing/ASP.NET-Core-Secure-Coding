namespace SecureDataDemo.Infrastructure.Entities;

/// <summary>
/// Represents a customer order.
/// </summary>
public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }

    // TODO: Notes field can accidentally contain sensitive information (PII, payment details, etc.)
    // We will discuss secure logging patterns to avoid leaking this in logs.
    // Also consider sanitizing or encrypting notes that might contain sensitive data.
    public string? Notes { get; set; }

    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

    // TODO: Add ArchivedOn to support data retention policies.
    // We will implement automatic archival in the Data Retention lecture.
    public DateTime? ArchivedOn { get; set; }

    // Navigation properties
    public Customer Customer { get; set; } = null!;
    public PaymentDetail? PaymentDetail { get; set; }
}
