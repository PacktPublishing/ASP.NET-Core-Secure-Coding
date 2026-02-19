namespace SecureDataDemo.Api.Models;

/// <summary>
/// DTO for detailed order view with payment information.
/// </summary>
public class OrderDetailDto
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedOn { get; set; }
    public CustomerSummaryDto Customer { get; set; } = null!;
    public PaymentDetailDto? PaymentDetail { get; set; }
}
