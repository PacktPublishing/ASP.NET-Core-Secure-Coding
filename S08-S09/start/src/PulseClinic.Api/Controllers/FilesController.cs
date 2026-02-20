using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PulseClinic.Api.Models;
using PulseClinic.Data;
using PulseClinic.Data.Entities;
using System.Security.Cryptography;

namespace PulseClinic.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FilesController : ControllerBase
{
    private readonly PulseClinicDbContext _context;
    private readonly ILogger<FilesController> _logger;
    private readonly string _uploadRoot;

    public FilesController(
        PulseClinicDbContext context,
        ILogger<FilesController> logger,
        IWebHostEnvironment env)
    {
        _context = context;
        _logger = logger;
        
        // Store uploads in ./app_data/uploads
        _uploadRoot = Path.Combine(env.ContentRootPath, "app_data", "uploads");
        Directory.CreateDirectory(_uploadRoot);
    }

    /// <summary>
    /// Uploads a file with multiple vulnerabilities.
    /// VULNERABLE (Lecture 77): No file size limits.
    /// VULNERABLE (Lecture 77): No content-type validation or allowlist.
    /// VULNERABLE (Lecture 78): Path traversal via unsafe Path.Combine.
    /// VULNERABLE (Lecture 79): No file signature/magic number validation.
    /// VULNERABLE (Lecture 80): No virus scanning or quarantine.
    /// </summary>
    [HttpPost("upload")]
    public async Task<ActionResult<UploadedFileResponse>> UploadFile(
        [FromForm] FileUploadRequest request,
        IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("No file provided");
        }

        // VULNERABLE (Lecture 77): No file size limit check
        // Attacker can upload multi-GB files to exhaust disk space
        _logger.LogInformation("Uploading file: {FileName}, Size: {Size} bytes", 
            file.FileName, file.Length);

        // VULNERABLE (Lecture 77): No content-type allowlist
        // Accepts .exe, .dll, .ps1, .sh, etc. - any file type
        
        // VULNERABLE (Lecture 78): Using original filename directly without sanitization
        // Attacker can provide: "../../../../../../windows/system32/evil.exe"
        var storedFileName = file.FileName; // No GUID, no sanitization!
        
        // VULNERABLE (Lecture 78): Path.Combine with unsanitized filename enables path traversal
        var filePath = Path.Combine(_uploadRoot, storedFileName);
        
        _logger.LogInformation("Saving to: {FilePath}", filePath);

        // VULNERABLE (Lecture 79): No file signature validation
        // Attacker can rename malware.exe to document.pdf and bypass basic checks
        
        // Save the file
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        // Compute SHA256 hash
        string hash;
        using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
        {
            var hashBytes = await SHA256.HashDataAsync(stream);
            hash = Convert.ToHexString(hashBytes).ToLowerInvariant();
        }

        // VULNERABLE (Lecture 80): No virus scanning, no quarantine
        // File is immediately available for download - could be malware
        var uploadedFile = new UploadedFile
        {
            Id = Guid.NewGuid(),
            PatientIntakeId = request.PatientIntakeId,
            OriginalFileName = file.FileName,
            StoredFileName = storedFileName,
            ContentType = file.ContentType,
            Size = file.Length,
            Sha256 = hash,
            ScanStatus = "Uploaded", // No actual scanning performed!
            CreatedOn = DateTimeOffset.UtcNow
        };

        _context.UploadedFiles.Add(uploadedFile);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetFile),
            new { id = uploadedFile.Id },
            MapToResponse(uploadedFile));
    }

    /// <summary>
    /// Downloads a file by ID.
    /// VULNERABLE (Lecture 80): No scan status check before download.
    /// VULNERABLE (Lecture 78): Serves files from potentially traversed paths.
    /// </summary>
    [HttpGet("{id}/download")]
    public async Task<IActionResult> DownloadFile(Guid id)
    {
        var file = await _context.UploadedFiles.FindAsync(id);
        
        if (file == null)
        {
            return NotFound();
        }

        // VULNERABLE (Lecture 80): No check for ScanStatus
        // Should reject if ScanStatus == "Quarantined" or "Rejected"
        // But we serve it anyway!

        var filePath = Path.Combine(_uploadRoot, file.StoredFileName);
        
        if (!System.IO.File.Exists(filePath))
        {
            return NotFound("File not found on disk");
        }

        var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
        
        return File(fileBytes, file.ContentType, file.OriginalFileName);
    }

    /// <summary>
    /// Gets file metadata by ID.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<UploadedFileResponse>> GetFile(Guid id)
    {
        var file = await _context.UploadedFiles.FindAsync(id);
        
        if (file == null)
        {
            return NotFound();
        }

        return MapToResponse(file);
    }

    /// <summary>
    /// Lists all uploaded files.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<UploadedFileResponse>>> ListFiles()
    {
        var files = await _context.UploadedFiles.ToListAsync();
        
        // Sort in memory due to SQLite DateTimeOffset limitations
        var sortedFiles = files.OrderByDescending(f => f.CreatedOn).ToList();

        return sortedFiles.Select(MapToResponse).ToList();
    }

    private static UploadedFileResponse MapToResponse(UploadedFile file)
    {
        return new UploadedFileResponse
        {
            Id = file.Id,
            PatientIntakeId = file.PatientIntakeId,
            OriginalFileName = file.OriginalFileName,
            ContentType = file.ContentType,
            Size = file.Size,
            Sha256 = file.Sha256,
            ScanStatus = file.ScanStatus,
            CreatedOn = file.CreatedOn
        };
    }
}
