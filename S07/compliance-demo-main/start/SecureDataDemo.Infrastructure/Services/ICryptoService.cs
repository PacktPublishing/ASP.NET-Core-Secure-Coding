namespace SecureDataDemo.Infrastructure.Services;

/// <summary>
/// Interface for cryptographic operations.
/// Used to encrypt and decrypt sensitive data.
/// </summary>
public interface ICryptoService
{
    /// <summary>
    /// Encrypts plaintext data.
    /// </summary>
    /// <param name="plaintext">The data to encrypt</param>
    /// <returns>Encrypted ciphertext</returns>
    Task<string> EncryptAsync(string plaintext);

    /// <summary>
    /// Decrypts ciphertext back to plaintext.
    /// </summary>
    /// <param name="ciphertext">The encrypted data</param>
    /// <returns>Decrypted plaintext</returns>
    Task<string> DecryptAsync(string ciphertext);
}
