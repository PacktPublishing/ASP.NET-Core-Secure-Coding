namespace SecureDataDemo.Infrastructure.Services;

/// <summary>
/// Interface for data protection operations using ASP.NET Core Data Protection APIs.
/// This is designed for protecting data at rest, especially for scenarios like:
/// - Payment tokens
/// - Session data
/// - Cookies
/// - Other application secrets
/// </summary>
public interface IDataProtectionService
{
    /// <summary>
    /// Protects (encrypts) the specified data.
    /// </summary>
    /// <param name="plaintext">Data to protect</param>
    /// <param name="purpose">Purpose string for key derivation (optional but recommended)</param>
    /// <returns>Protected data as a string</returns>
    string Protect(string plaintext, string? purpose = null);

    /// <summary>
    /// Unprotects (decrypts) the specified data.
    /// </summary>
    /// <param name="protectedData">Data to unprotect</param>
    /// <param name="purpose">Purpose string used during protection (must match)</param>
    /// <returns>Original plaintext</returns>
    string Unprotect(string protectedData, string? purpose = null);
}
