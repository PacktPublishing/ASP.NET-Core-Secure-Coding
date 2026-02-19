namespace SecureDataDemo.Api.Models;

/// <summary>
/// DTO for customer list view.
/// </summary>
public class CustomerListDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? City { get; set; }
    public string? Country { get; set; }
    public int OrdersCount { get; set; }
}
