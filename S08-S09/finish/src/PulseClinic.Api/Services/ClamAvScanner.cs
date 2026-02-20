using Microsoft.Extensions.Options;
using nClam;
using PulseClinic.Api.Models;

namespace PulseClinic.Api.Services;

public interface IAntivirusScanner
{
    Task<ScanResult> ScanAsync(Stream fileStream, CancellationToken cancellationToken = default);
    Task<bool> PingAsync(CancellationToken cancellationToken = default);
}

public sealed class ClamAvScanner : IAntivirusScanner
{
    private readonly ClamClient _clamClient;
    private readonly ILogger<ClamAvScanner> _logger;

    public ClamAvScanner(IOptions<ClamAvOptions> options, ILogger<ClamAvScanner> logger)
    {
        _logger = logger;
        var opts = options.Value;
        _clamClient = new ClamClient(opts.Host, opts.Port);
    }

    public async Task<bool> PingAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await _clamClient.PingAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ClamAV ping failed");
            return false;
        }
    }

    public async Task<ScanResult> ScanAsync(Stream fileStream, CancellationToken cancellationToken = default)
    {
        if (fileStream == null) throw new ArgumentNullException(nameof(fileStream));

        try
        {
            if (fileStream.CanSeek)
            {
                fileStream.Position = 0;
            }

            var scanResult = await _clamClient.SendAndScanFileAsync(fileStream);

            return new ScanResult
            {
                Status = scanResult.Result switch
                {
                    ClamScanResults.Clean => ScanStatus.Clean,
                    ClamScanResults.VirusDetected => ScanStatus.Infected,
                    _ => ScanStatus.Error
                },
                VirusName = scanResult.InfectedFiles?.FirstOrDefault()?.VirusName,
                RawResponse = scanResult.RawResult
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error scanning file with ClamAV");
            return new ScanResult
            {
                Status = ScanStatus.Error,
                RawResponse = $"Error scanning file: {ex.Message}"
            };
        }
    }
}