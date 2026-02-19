using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace SecureDataDemo.Infrastructure.Services;

/// <summary>
/// AES-based cryptographic service for encrypting/decrypting sensitive data.
/// This is a skeleton implementation with TODOs for students to complete.
/// </summary>
public class AesCryptoService : ICryptoService
{
    // TODO: Implement AES encryption here using proper cryptographic practices:
    // 
    // 1. Use a 256-bit key from secure configuration (NOT hardcoded!)
    //    - Store the key in Azure Key Vault, AWS Secrets Manager, or similar in production
    //    - For this demo, we'll use appsettings.json with a warning comment
    // 
    // 2. Generate a random Initialization Vector (IV) for EACH encryption operation
    //    - The IV doesn't need to be secret, but must be unique per encryption
    //    - Store the IV alongside the ciphertext (e.g., prepend it)
    // 
    // 3. Use authenticated encryption mode if available (AES-GCM is recommended)
    //    - This provides both confidentiality and integrity
    //    - Falls back to AES-CBC with HMAC if GCM is not available
    // 
    // 4. Return a combined string format that includes:
    //    - IV (or nonce for GCM)
    //    - Ciphertext
    //    - Authentication tag (for GCM)
    //    - All base64 encoded for easy storage in database string fields
    // 
    // Example format: [base64(IV)][delimiter][base64(ciphertext)][delimiter][base64(tag)]
    // Or for a simpler approach: base64(IV + ciphertext + tag as single byte array)

    private readonly byte[] _key;

    public AesCryptoService(IConfiguration configuration)
    {
        var keyBase64 = configuration["Crypto:Key"];
        if (string.IsNullOrWhiteSpace(keyBase64))
        {
            throw new InvalidOperationException("Encryption key not configured. Set configuration key 'Crypto:Key' (base64, 32 bytes).");
        }

        try
        {
            _key = Convert.FromBase64String(keyBase64);
        }
        catch (FormatException ex)
        {
            throw new InvalidOperationException("Crypto:Key is not valid base64.", ex);
        }

        if (_key.Length != 32)
        {
            throw new InvalidOperationException("Crypto:Key must be 32 bytes (base64-encoded 256-bit key).");
        }
    }

    public Task<string> EncryptAsync(string plaintext)
    {
        if (plaintext is null)
        {
            throw new ArgumentNullException(nameof(plaintext));
        }

        var plainBytes = Encoding.UTF8.GetBytes(plaintext);

        // 12-byte nonce recommended for AES-GCM
        var nonce = new byte[12];
        RandomNumberGenerator.Fill(nonce);

        var ciphertext = new byte[plainBytes.Length];
        var tag = new byte[16]; // default tag size for AesGcm

        // Use the AesGcm constructor that accepts the tag size to avoid SYSLIB0053 warnings
        using var aesGcm = new AesGcm(_key, tag.Length);
        aesGcm.Encrypt(nonce, plainBytes, ciphertext, tag, null);

        var output = new byte[nonce.Length + ciphertext.Length + tag.Length];
        Buffer.BlockCopy(nonce, 0, output, 0, nonce.Length);
        Buffer.BlockCopy(ciphertext, 0, output, nonce.Length, ciphertext.Length);
        Buffer.BlockCopy(tag, 0, output, nonce.Length + ciphertext.Length, tag.Length);

        var base64 = Convert.ToBase64String(output);
        return Task.FromResult(base64);
    }

    public Task<string> DecryptAsync(string ciphertext)
    {
        if (ciphertext is null)
        {
            throw new ArgumentNullException(nameof(ciphertext));
        }

        byte[] combined;
        try
        {
            combined = Convert.FromBase64String(ciphertext);
        }
        catch (FormatException ex)
        {
            throw new InvalidOperationException("Ciphertext is not valid base64.", ex);
        }

        if (combined.Length < 12 + 16)
        {
            throw new InvalidOperationException("Ciphertext is too short to contain nonce + tag.");
        }

        var nonce = new byte[12];
        var tag = new byte[16];
        var cipherLen = combined.Length - nonce.Length - tag.Length;
        var cipherBytes = new byte[cipherLen];

        Buffer.BlockCopy(combined, 0, nonce, 0, nonce.Length);
        Buffer.BlockCopy(combined, nonce.Length, cipherBytes, 0, cipherLen);
        Buffer.BlockCopy(combined, nonce.Length + cipherLen, tag, 0, tag.Length);

        var plainBytes = new byte[cipherLen];

        using var aesGcm = new AesGcm(_key, tag.Length);
        aesGcm.Decrypt(nonce, cipherBytes, tag, plainBytes, null);

        var plainText = Encoding.UTF8.GetString(plainBytes);
        return Task.FromResult(plainText);
    }

    // TODO: Add helper methods:
    // - private byte[] GetKeyFromConfiguration()
    // - private byte[] GenerateRandomBytes(int length)
    // - private string EncodeForStorage(byte[] nonce, byte[] ciphertext, byte[] tag)
    // - private (byte[] nonce, byte[] ciphertext, byte[] tag) DecodeFromStorage(string encoded)
}
