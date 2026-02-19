namespace SecureDataDemo.Infrastructure.Services;

/// <summary>
/// INSECURE placeholder implementation of ICryptoService.
/// This is intentionally insecure for teaching purposes.
/// </summary>
public class DummyCryptoService : ICryptoService
{
    // TODO: Replace this placeholder with real AES encryption (symmetric crypto) using System.Security.Cryptography.
    // SECURITY WARNING: This implementation provides NO security - it's just a base64 encoding!
    // Students will learn to implement proper AES-256 encryption in the "Implementing AES Encryption in C#" lecture.

    public Task<string> EncryptAsync(string plaintext)
    {
        // INSECURE: Just base64 encoding, not real encryption!
        // Anyone can decode this easily.
        var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plaintext);
        var base64 = Convert.ToBase64String(plainTextBytes);
        return Task.FromResult(base64);
    }

    public Task<string> DecryptAsync(string ciphertext)
    {
        // INSECURE: Just base64 decoding, not real decryption!
        var base64EncodedBytes = Convert.FromBase64String(ciphertext);
        var plaintext = System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
        return Task.FromResult(plaintext);
    }
}
