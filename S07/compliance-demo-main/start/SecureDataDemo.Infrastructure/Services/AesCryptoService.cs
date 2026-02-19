using System.Security.Cryptography;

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

    private readonly string _encryptionKey;

    public AesCryptoService()
    {
        // TODO: Load encryption key from configuration
        // PLACEHOLDER: Using a dummy key for now
        _encryptionKey = "PLACEHOLDER_KEY_REPLACE_WITH_CONFIG";
    }

    public Task<string> EncryptAsync(string plaintext)
    {
        // TODO: Implement AES-256-GCM encryption:
        // 
        // using var aes = new AesGcm(keyBytes);
        // - Generate random nonce (12 bytes for GCM)
        // - Encrypt plaintext
        // - Get authentication tag
        // - Combine nonce + ciphertext + tag
        // - Return as base64 string
        //
        // Reference: https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.aesgcm

        throw new NotImplementedException(
            "AES encryption not yet implemented. " +
            "This will be completed in the 'Implementing AES Encryption in C#' lecture.");
    }

    public Task<string> DecryptAsync(string ciphertext)
    {
        // TODO: Implement AES-256-GCM decryption:
        // 
        // - Parse the base64 string back to bytes
        // - Extract nonce, ciphertext, and tag
        // - Decrypt using AesGcm
        // - Verify authentication tag (automatic with AesGcm.Decrypt)
        // - Return plaintext
        //
        // IMPORTANT: Handle authentication failures - they indicate tampering!

        throw new NotImplementedException(
            "AES decryption not yet implemented. " +
            "This will be completed in the 'Implementing AES Encryption in C#' lecture.");
    }

    // TODO: Add helper methods:
    // - private byte[] GetKeyFromConfiguration()
    // - private byte[] GenerateRandomBytes(int length)
    // - private string EncodeForStorage(byte[] nonce, byte[] ciphertext, byte[] tag)
    // - private (byte[] nonce, byte[] ciphertext, byte[] tag) DecodeFromStorage(string encoded)
}
