namespace SecureDataDemo.Api.Models;

/// <summary>
/// DTO for creating a new order with payment information.
/// </summary>
public class CreateOrderDto
{
    public int CustomerId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string? Notes { get; set; }
    
    // Payment information
    public string CardHolderName { get; set; } = string.Empty;
    public string CardNumberLast4 { get; set; } = string.Empty;
    public string CardToken { get; set; } = string.Empty;
    public string BillingEmail { get; set; } = string.Empty;
}
