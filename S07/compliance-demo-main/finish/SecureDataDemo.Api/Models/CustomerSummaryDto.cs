namespace SecureDataDemo.Api.Models;

/// <summary>
/// DTO for customer summary (used in order details).
/// </summary>
public class CustomerSummaryDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
