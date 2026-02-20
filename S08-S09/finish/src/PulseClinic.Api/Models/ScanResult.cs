namespace PulseClinic.Api.Models;

public enum ScanStatus
{
    Clean,
    Infected,
    Error
}

public sealed class ScanResult
{
    public ScanStatus Status { get; init; }
    public string? VirusName { get; init; }
    public string? RawResponse { get; init; }

    public bool IsClean => Status == ScanStatus.Clean;
    public bool IsInfected => Status == ScanStatus.Infected;
}

public sealed class ClamAvOptions
{
    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 3310;

    /// <summary>
    /// Max bytes to stream; ClamAV defaults to 25MB in many configs.
    /// </summary>
    public long MaxStreamSizeBytes { get; set; } = 25L * 1024L * 1024L;

    public TimeSpan ConnectTimeout { get; set; } = TimeSpan.FromSeconds(5);
    public TimeSpan ReadWriteTimeout { get; set; } = TimeSpan.FromSeconds(30);
}
