using System.ComponentModel.DataAnnotations;

namespace PulseClinic.Api.CustomValidations;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public class MaxFileSizeAttribute : ValidationAttribute
{
    private readonly long _maxFileSize;

    /// <summary>
    /// Creates a MaxFileSizeAttribute with specified maximum size in bytes.
    /// </summary>
    /// <param name="maxFileSize">Maximum file size in bytes</param>
    public MaxFileSizeAttribute(long maxFileSize)
    {
        _maxFileSize = maxFileSize;
    }

    public override bool IsValid(object? value)
    {
        if (value is IFormFile file)
        {
            return file.Length <= _maxFileSize;
        }

        // If null, it's handled by [Required] attribute
        return true;
    }

    public override string FormatErrorMessage(string name)
    {
        var maxSizeMB = _maxFileSize / (1024.0 * 1024.0);
        return $"The maximum file size allowed is {maxSizeMB:F1} MB.";
    }
}
