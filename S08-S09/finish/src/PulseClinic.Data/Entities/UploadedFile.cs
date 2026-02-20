namespace PulseClinic.Data.Entities;

/// <summary>
/// Represents an uploaded file attachment, potentially containing malicious content.
/// </summary>
public class UploadedFile
{
    public Guid Id { get; set; }
    
    // VULNERABLE (Lecture 77): Nullable allows orphaned files unrelated to patients
    public Guid? PatientIntakeId { get; set; }
    
    // VULNERABLE (Lecture 78): Original filename stored as-is, used unsafely in file operations
    public string OriginalFileName { get; set; } = string.Empty;
    
    // VULNERABLE (Lecture 78): Stored filename uses original name, enabling path traversal
    public string StoredFileName { get; set; } = string.Empty;
    
    // VULNERABLE (Lecture 77): No validation on content type - accepts anything
    public string ContentType { get; set; } = string.Empty;
    
    // VULNERABLE (Lecture 77): No size limits enforced at entity level
    public long Size { get; set; }
    
    // SHA256 hash computed but not validated against known malware signatures
    public string Sha256 { get; set; } = string.Empty;
    
    // VULNERABLE (Lecture 79): No enforcement of scan status - any value accepted
    // Should be restricted to "Uploaded", "Quarantined", "Rejected"
    public string ScanStatus { get; set; } = "Uploaded";
    
    public DateTimeOffset CreatedOn { get; set; }
    
    // Navigation property
    public PatientIntake? PatientIntake { get; set; }
}
