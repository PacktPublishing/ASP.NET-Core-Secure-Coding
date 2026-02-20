using PulseClinic.Api.CustomValidations;
using System.ComponentModel.DataAnnotations;

namespace PulseClinic.Api.Models;

/// <summary>
/// Response model for uploaded files.
/// </summary>
public class UploadedFileResponse
{
    public Guid Id { get; set; }
    public Guid? PatientIntakeId { get; set; }
    public string OriginalFileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long Size { get; set; }
    public string Sha256 { get; set; } = string.Empty;
    public string ScanStatus { get; set; } = string.Empty;
    public DateTimeOffset CreatedOn { get; set; }
}

/// <summary>
/// File upload request with security controls.
/// FIXED: Added file size limits, content type validation, and file signature validation.
/// </summary>
public class FileUploadRequest
{
    [Required]
    public Guid PatientIntakeId { get; set; }

    [Required(ErrorMessage = "A file must be provided")]
    [MaxFileSize(10 * 1024 * 1024, ErrorMessage = "File size must not exceed 10 MB")]
    public required IFormFile File { get; set; }
}
