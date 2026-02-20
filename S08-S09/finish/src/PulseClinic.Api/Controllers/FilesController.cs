using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PulseClinic.Api.Models;
using PulseClinic.Api.Services;
using PulseClinic.Data;
using PulseClinic.Data.Entities;
using System.Security.Cryptography;
using System.Threading;

namespace PulseClinic.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FilesController : ControllerBase
{
    private readonly PulseClinicDbContext _context;
    private readonly ILogger<FilesController> _logger;
    private readonly string _uploadRoot;
    private readonly string _quarantineRoot;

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
        
        // Store quarantined files in ./app_data/quarantine
        _quarantineRoot = Path.Combine(env.ContentRootPath, "app_data", "quarantine");
        Directory.CreateDirectory(_quarantineRoot);
    }

    /// <summary>
    /// Uploads a file with multiple vulnerabilities.
    /// FIXED: No file size limits.
    /// FIXED: No content-type validation or allowlist.
    /// FIXED: Path traversal via unsafe Path.Combine.
    /// FIXED: Virus scanning with quarantine workflow.
    /// </summary>
    [HttpPost("upload")]
    public async Task<ActionResult<UploadedFileResponse>> UploadFile(
        [FromServices] IFileValidationService fileValidation,
        [FromServices] IAntivirusScanner antivirusScanner,
        [FromForm] FileUploadRequest request,
        CancellationToken ct)
    {
        var validation = await fileValidation.ValidateAsync(request.File, ct);
        if (!validation.IsValid)
            return BadRequest(new { message = validation.Reason });
        
        var fileExtension = Path.GetExtension(request.File.FileName);
        var storedFileName = $"{Guid.NewGuid()}{fileExtension}";
        
        // Save to quarantine first
        var quarantinePath = Path.Combine(_quarantineRoot, storedFileName);
        var fullQuarantinePath = Path.GetFullPath(quarantinePath);

        if (!fullQuarantinePath.StartsWith(Path.GetFullPath(_quarantineRoot)))
        {
            _logger.LogError("Security violation: Generated path is outside quarantine directory");
            return BadRequest("Invalid file path");
        }

        _logger.LogInformation("Saving file to quarantine: FileId={StoredFileName}", storedFileName);
        
        // Save the file to quarantine
        await using (var stream = new FileStream(quarantinePath, FileMode.Create))
        {
            await request.File.CopyToAsync(stream, ct);
        }

        // Compute SHA256 hash while in quarantine
        string hash;
        await using (var stream = new FileStream(quarantinePath, FileMode.Open, FileAccess.Read))
        {
            var hashBytes = await SHA256.HashDataAsync(stream, ct);
            hash = Convert.ToHexString(hashBytes).ToLowerInvariant();
        }

        // Perform virus scanning while file is in quarantine
        string scanStatus;
        string? virusName = null;
        string finalPath = quarantinePath;
        
        try
        {
            await using var stream = new FileStream(quarantinePath, FileMode.Open, FileAccess.Read);
            var scanResult = await antivirusScanner.ScanAsync(stream, ct);

            switch (scanResult.Status)
            {
                case ScanStatus.Clean:
                    scanStatus = "Clean";
                    _logger.LogInformation("File {StoredFileName} passed virus scan, moving to uploads", storedFileName);

                    // Move file from quarantine to uploads
                    var uploadPath = Path.Combine(_uploadRoot, storedFileName);
                    // Close the stream before moving
                    stream.Close();
                    System.IO.File.Move(quarantinePath, uploadPath, overwrite: false);
                    finalPath = uploadPath;
                    break;

                case ScanStatus.Infected:
                    scanStatus = "Quarantined";
                    virusName = scanResult.VirusName;
                    _logger.LogWarning("File {StoredFileName} infected with {VirusName}, keeping in quarantine",
                        storedFileName, virusName);
                    // File stays in quarantine directory
                    finalPath = quarantinePath;
                    return BadRequest("No viruses are accepted");

                case ScanStatus.Error:
                default:
                    scanStatus = "ScanError";
                    _logger.LogError("Error scanning file {FileName}: {Error}",
                        request.File.FileName, scanResult.RawResponse);
                    // Keep in quarantine on scan error
                    finalPath = quarantinePath;
                    return BadRequest("No viruses are accepted");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception during virus scan for file {FileName}", request.File.FileName);
            scanStatus = "ScanError";
            // Keep in quarantine on exception
            finalPath = quarantinePath;
            return BadRequest("No viruses are accepted");
        }

        var uploadedFile = new UploadedFile
        {
            Id = Guid.NewGuid(),
            PatientIntakeId = request.PatientIntakeId,
            OriginalFileName = request.File.FileName,
            StoredFileName = storedFileName,
            ContentType = request.File.ContentType,
            Size = request.File.Length,
            Sha256 = hash,
            ScanStatus = scanStatus,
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
    /// FIXED: Checks scan status before download and validates path.
    /// </summary>
    [HttpGet("{id}/download")]
    public async Task<IActionResult> DownloadFile(Guid id)
    {
        var file = await _context.UploadedFiles.FindAsync(id);
        
        if (file == null)
        {
            return NotFound();
        }

        // Check scan status - only allow clean files to be downloaded
        if (file.ScanStatus != "Clean")
        {
            _logger.LogWarning("Blocked download attempt for file {FileId} with status {Status}", 
                id, file.ScanStatus);
            return BadRequest(new { message = $"File cannot be downloaded. Status: {file.ScanStatus}" });
        }

        var filePath = Path.Combine(_uploadRoot, file.StoredFileName);
        var fullPath = Path.GetFullPath(filePath);
        
        // Validate that the resolved path is within the upload directory
        if (!fullPath.StartsWith(Path.GetFullPath(_uploadRoot)))
        {
            _logger.LogError("Security violation: Attempted path traversal for file {FileId}", id);
            return BadRequest("Invalid file path");
        }
        
        if (!System.IO.File.Exists(filePath))
        {
            return NotFound("File not found on disk");
        }

        var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
        
        // Use a safe content type to prevent content type attacks
        var safeContentType = file.ContentType;
        if (string.IsNullOrWhiteSpace(safeContentType) || 
            !IsAllowedContentType(safeContentType))
        {
            safeContentType = "application/octet-stream";
        }

        return File(fileBytes, safeContentType, file.OriginalFileName);
    }

    private static bool IsAllowedContentType(string contentType)
    {
        var allowed = new[]
        {
            "image/png",
            "image/jpeg",
            "image/jpg",
            "text/plain",
            "application/pdf",
            "application/octet-stream"
        };
        
        return allowed.Contains(contentType, StringComparer.OrdinalIgnoreCase);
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
