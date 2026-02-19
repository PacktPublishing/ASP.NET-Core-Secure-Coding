using Microsoft.AspNetCore.DataProtection;

namespace SecureDataDemo.Infrastructure.Services;

/// <summary>
/// Data Protection service implementation - SKELETON for teaching purposes.
/// This will wrap ASP.NET Core Data Protection APIs.
/// </summary>
public class DataProtectionService(IDataProtectionProvider provider) : IDataProtectionService
{
    private const string DefaultPurpose = "SecureDataDemo.PaymentProtection";
    // TODO: Wire up ASP.NET Core Data Protection for encrypting CardToken or other secrets at rest.
    // 
    // Steps to implement:
    // 1. Add Microsoft.AspNetCore.DataProtection NuGet package (if not already referenced)
    // 
    // 2. Inject IDataProtectionProvider in constructor:
    //    private readonly IDataProtector _protector;
    //    public DataProtectionService(IDataProtectionProvider provider)
    //    {
    //        _protector = provider.CreateProtector("SecureDataDemo.PaymentProtection");
    //    }
    // 
    // 3. Configure Data Protection in Program.cs:
    //    builder.Services.AddDataProtection()
    //        .PersistKeysToFileSystem(new DirectoryInfo(@"./keys"))
    //        .SetApplicationName("SecureDataDemo");
    // 
    // 4. Implement Protect/Unprotect methods using _protector
    // 
    // Benefits of Data Protection APIs:
    // - Automatic key management and rotation
    // - Purpose strings for key isolation
    // - Built-in support for key persistence
    // - Integrates well with ASP.NET Core infrastructure
    // 
    // Reference: https://learn.microsoft.com/en-us/aspnet/core/security/data-protection/

    public string Protect(string plaintext, string? purpose = null)
    {
        // TODO: Implement using IDataProtector.Protect()
        // If purpose is provided, create a purpose-specific protector

        if (plaintext is null) throw new ArgumentNullException(nameof(plaintext));

        var protector = provider.CreateProtector(purpose ?? DefaultPurpose);
        return protector.Protect(plaintext);
    }

    public string Unprotect(string protectedData, string? purpose = null)
    {
        // TODO: Implement using IDataProtector.Unprotect()
        // Make sure to use the same purpose string that was used during protection

        if (protectedData is null) throw new ArgumentNullException(nameof(protectedData));

        var protector = provider.CreateProtector(purpose ?? DefaultPurpose);
        try
        {
            return protector.Unprotect(protectedData);
        }
        catch (Exception ex)
        {
            // Wrap and rethrow to make failures explicit to callers
            throw new InvalidOperationException("Failed to unprotect data. Data may be corrupted or purpose string may not match.", ex);
        }
    }
}
