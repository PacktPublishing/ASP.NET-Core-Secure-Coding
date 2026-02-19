namespace SecureDataDemo.Api.Models;

/// <summary>
/// DTO for payment details.
/// </summary>
public class PaymentDetailDto
{
    public string CardHolderName { get; set; } = string.Empty;
    
    // Note: Only showing last 4 digits is acceptable for display
    public string CardNumberLast4 { get; set; } = string.Empty;
    
    public string BillingEmail { get; set; } = string.Empty;
    
    // TODO: SECURITY CONCERN - Should we expose the card token in API responses?
    // Even tokenized data can be sensitive. Consider whether this needs to be returned.
    // For now, we're NOT exposing it, but students will discuss this in lectures.
}
