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
/// VULNERABLE (Lecture 77-80): File upload with no security controls.
/// This model intentionally lacks:
/// - File size limits
/// - Content type allowlist
/// - File signature validation
/// - Filename sanitization
/// </summary>
public class FileUploadRequest
{
    // VULNERABLE: Optional PatientIntakeId allows orphaned files
    public Guid? PatientIntakeId { get; set; }
}
