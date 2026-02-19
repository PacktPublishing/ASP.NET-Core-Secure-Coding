namespace SecureDataDemo.Api.Models;

/// <summary>
/// DTO for order summary (used in customer details).
/// </summary>
public class OrderSummaryDto
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public DateTime CreatedOn { get; set; }
}
