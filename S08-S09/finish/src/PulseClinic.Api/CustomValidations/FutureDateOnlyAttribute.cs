using System.ComponentModel.DataAnnotations;

namespace PulseClinic.Api.CustomValidations;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
public class FutureDateOnlyAttribute : ValidationAttribute
{
    public bool AllowToday { get; set; } = false;

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is DateOnly date)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            if (AllowToday ? date < today : date <= today)
            {
                return new ValidationResult(ErrorMessage ?? $"{validationContext.DisplayName} must be a future date.");
            }
        }

        return ValidationResult.Success;
    }
}