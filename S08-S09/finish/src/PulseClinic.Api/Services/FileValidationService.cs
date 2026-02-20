using Microsoft.Extensions.Options;
using System.Globalization;

public interface IFileValidationService
{
    Task<FileValidationResult> ValidateAsync(IFormFile file, CancellationToken ct);
}

public sealed class FileValidationService : IFileValidationService
{
    private readonly FileValidationOptions _options;
    private readonly int _maxSignatureBytes;

    public FileValidationService(IOptions<FileValidationOptions> options)
    {
        _options = options.Value;

        // Read enough bytes to match the longest signature in the allowlist
        _maxSignatureBytes = _options.AllowedSignaturesByExtension.Values
            .SelectMany(x => x)
            .Select(sig => sig.Replace(" ", "", StringComparison.Ordinal).Length / 2)
            .DefaultIfEmpty(16)
            .Max();
    }

    public async Task<FileValidationResult> ValidateAsync(IFormFile file, CancellationToken ct)
    {
        if (file is null || file.Length == 0)
            return new(false, "No file uploaded.");

        var ext = (Path.GetExtension(file.FileName) ?? "").Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(ext))
            return new(false, "File extension is required.");

        if (_options.DeniedExtensions.Any(d => d.Equals(ext, StringComparison.OrdinalIgnoreCase)))
        {
            return new(false, $"File type '{ext}' is blocked for security reasons (SVG can enable XSS).");
        }

        if (!_options.AllowedSignaturesByExtension.TryGetValue(ext, out var allowedSigs) || allowedSigs.Count == 0)
            return new(false, $"File type '{ext}' is not allowed.");

        // Read header bytes (only the first N bytes; efficient)
        var header = await ReadHeaderAsync(file, _maxSignatureBytes, ct);

        // Compare against any allowed signature for that extension (jpeg can have multiple)
        foreach (var sigHex in allowedSigs)
        {
            var sig = HexToBytes(sigHex);
            if (header.Length < sig.Length) continue;

            var match = true;
            for (var i = 0; i < sig.Length; i++)
            {
                if (header[i] != sig[i]) { match = false; break; }
            }

            if (match)
                return new(true, MatchedExtension: ext);
        }

        return new(false, "File contents do not match the declared file type (signature mismatch).");
    }

    private static async Task<byte[]> ReadHeaderAsync(IFormFile file, int bytesToRead, CancellationToken ct)
    {
        await using var stream = file.OpenReadStream();
        var buffer = new byte[bytesToRead];
        var read = 0;

        while (read < buffer.Length)
        {
            var n = await stream.ReadAsync(buffer.AsMemory(read, buffer.Length - read), ct);
            if (n == 0) break;
            read += n;
        }

        return read == buffer.Length ? buffer : buffer[..read];
    }

    private static byte[] HexToBytes(string hex)
    {
        hex = hex.Replace(" ", "", StringComparison.Ordinal).Trim();
        if (hex.Length % 2 != 0)
            throw new FormatException("Signature hex must have even length.");

        var bytes = new byte[hex.Length / 2];
        for (var i = 0; i < bytes.Length; i++)
        {
            bytes[i] = byte.Parse(hex.Substring(i * 2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        }
        return bytes;
    }
}


public sealed record FileValidationResult(bool IsValid, string? Reason = null, string? MatchedExtension = null);

public sealed class FileValidationOptions
{
    public List<string> DeniedExtensions { get; init; } = new();
    public Dictionary<string, List<string>> AllowedSignaturesByExtension { get; init; }
        = new(StringComparer.OrdinalIgnoreCase);
}
