using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using SecureDataDemo.Infrastructure.Attributes;
using SecureDataDemo.Infrastructure.Services;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace SecureDataDemo.Infrastructure.Interceptors;

public class SensitiveDataSaveChangesInterceptor(ICryptoService cryptoService, 
    IDataProtectionService dataProtectionService) : SaveChangesInterceptor
{
    public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
    {
        var context = eventData.Context;
        if (context != null)
        {
            // run synchronously by blocking on the async implementation
            EncryptSensitivePropertiesAsync(context, CancellationToken.None).GetAwaiter().GetResult();
        }
        return base.SavedChanges(eventData, result);
    }

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
    DbContextEventData eventData,
    InterceptionResult<int> result,
    CancellationToken cancellationToken = default)
    {
        var context = eventData.Context;
        if (context != null)
        {
            await EncryptSensitivePropertiesAsync(context, cancellationToken).ConfigureAwait(false);
        }

        return await base.SavingChangesAsync(eventData, result, cancellationToken).ConfigureAwait(false);
    }

    private async Task EncryptSensitivePropertiesAsync(DbContext context, CancellationToken cancellationToken)
    {
        var entries = context.ChangeTracker
            .Entries()
            .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

        foreach (var entry in entries)
        {
            var entity = entry.Entity;
            if (entity == null) continue;

            var entityType = entity.GetType();

            foreach (var propEntry in entry.Properties.Where(p => p.Metadata.ClrType == typeof(string)))
            {
                if (propEntry.CurrentValue is not string currentString || string.IsNullOrWhiteSpace(currentString))
                {
                    continue;
                }

                // Resolve CLR property to check attribute
                var propertyInfo = entityType.GetProperty(propEntry.Metadata.Name,
                                                           BindingFlags.Instance | BindingFlags.Public | BindingFlags.IgnoreCase);
                if (propertyInfo is null) continue;

                var sensitiveAttr = propertyInfo.GetCustomAttribute<SensitiveAttribute>();
                if (sensitiveAttr is null) continue;

                // Avoid double-encrypting: try to decrypt. If decrypt succeeds, assume already encrypted.
                var alreadyEncrypted = false;
                try
                {
                    if (sensitiveAttr.ProtectionMode == DataProtectionMode.DataProtection)
                    {
                        // If unprotect succeeds, assume already protected by Data Protection
                        dataProtectionService.Unprotect(currentString, propertyInfo.Name + "Protection");
                        alreadyEncrypted = true;
                    }
                    else
                    {
                        // Try AES crypto decryption - if succeeds assume already encrypted
                        await cryptoService.DecryptAsync(currentString).ConfigureAwait(false);
                        alreadyEncrypted = true;
                    }
                }
                catch
                {
                    alreadyEncrypted = false;
                }

                if (alreadyEncrypted) continue;

                // Encrypt and replace current value
                if (sensitiveAttr.ProtectionMode == DataProtectionMode.DataProtection)
                {
                    var protectedValue = dataProtectionService.Protect(currentString, propertyInfo.Name + "Protection");
                    propEntry.CurrentValue = protectedValue;
                }
                else
                {
                    var encrypted = await cryptoService.EncryptAsync(currentString).ConfigureAwait(false);
                    propEntry.CurrentValue = encrypted;
                }
            }
        }
    }
}
