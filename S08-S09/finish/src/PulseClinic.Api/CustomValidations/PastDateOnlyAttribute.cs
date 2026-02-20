using System.ComponentModel.DataAnnotations;

namespace PulseClinic.Api.CustomValidations;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
public class PastDateOnlyAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is DateOnly dateValue)
        {
            if (dateValue >= DateOnly.FromDateTime(DateTime.UtcNow))
            {
                return new ValidationResult(ErrorMessage ?? "The date must be in the past.");
            }
            return ValidationResult.Success;
        }
        return new ValidationResult(ErrorMessage ?? "Invalid date format.");
    }
}
