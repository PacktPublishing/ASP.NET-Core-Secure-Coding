using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace PulseClinic.Api.CustomValidations;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
public partial class SafePhoneAttribute : ValidationAttribute
{
    [GeneratedRegex(@"^\+?[\d\s\-\(\)]{10,20}$", RegexOptions.None, matchTimeoutMilliseconds: 100)]
    private static partial Regex PhoneRegex();

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not string phone || string.IsNullOrWhiteSpace(phone))
        {
            return ValidationResult.Success; // Use [Required] for mandatory check
        }

        try
        {
            if (!PhoneRegex().IsMatch(phone))
            {
                return new ValidationResult(ErrorMessage ?? $"{validationContext.DisplayName} has an invalid format.");
            }
        }
        catch (RegexMatchTimeoutException)
        {
            return new ValidationResult($"{validationContext.DisplayName} validation timed out (potential ReDoS attack detected).");
        }

        return ValidationResult.Success;
    }
}