using Microsoft.AspNetCore.Mvc;
using PulseClinic.Api.Services;

namespace PulseClinic.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly IAntivirusScanner _antivirusScanner;
    private readonly ILogger<HealthController> _logger;

    public HealthController(
        IAntivirusScanner antivirusScanner,
        ILogger<HealthController> logger)
    {
        _antivirusScanner = antivirusScanner;
        _logger = logger;
    }

    /// <summary>
    /// Tests connectivity to ClamAV antivirus scanner
    /// </summary>
    [HttpGet("clamav")]
    public async Task<IActionResult> TestClamAv(CancellationToken ct)
    {
        try
        {
            _logger.LogInformation("Testing ClamAV connectivity...");
            
            var isAvailable = await _antivirusScanner.PingAsync(ct);
            
            if (isAvailable)
            {
                _logger.LogInformation("ClamAV is available and responding");
                return Ok(new
                {
                    status = "healthy",
                    message = "ClamAV is available and responding to PING",
                    timestamp = DateTimeOffset.UtcNow
                });
            }
            else
            {
                _logger.LogWarning("ClamAV ping failed");
                return StatusCode(503, new
                {
                    status = "unavailable",
                    message = "ClamAV is not responding to PING. Check if container is running and accessible.",
                    timestamp = DateTimeOffset.UtcNow
                });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error testing ClamAV connectivity");
            return StatusCode(500, new
            {
                status = "error",
                message = $"Error connecting to ClamAV: {ex.Message}",
                exceptionType = ex.GetType().Name,
                timestamp = DateTimeOffset.UtcNow
            });
        }
    }
}