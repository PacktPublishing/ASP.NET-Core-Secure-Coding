using SecureDataDemo.Infrastructure.Attributes;

namespace SecureDataDemo.Api.Models;

/// <summary>
/// DTO for detailed customer view with orders.
/// </summary>
public class CustomerDetailDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }

    // TODO: Be careful exposing National ID in API responses!
    // In production, this should be encrypted or masked (e.g., show only last 4 digits)
    [Sensitive(DataClassification = DataClassification.HighlySensitive, Comment = "NationalId is highly sensitive - must be encrypted at rest and masked in responses.")]
    public string? NationalId { get; set; }
    
    public string? AddressLine1 { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
    public DateTime CreatedOn { get; set; }
    public List<OrderSummaryDto> Orders { get; set; } = new();
}
