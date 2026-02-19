using Microsoft.EntityFrameworkCore.Diagnostics;
using SecureDataDemo.Infrastructure.Attributes;
using SecureDataDemo.Infrastructure.Services;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace SecureDataDemo.Infrastructure.Interceptors;

public class SensitiveDataMaterializationInterceptor(ICryptoService cryptoService, 
    IDataProtectionService dataProtectionService) : IMaterializationInterceptor
{
    public object InitializedInstance(MaterializationInterceptionData materializationData, object entity)
    {
        // Call sync helper (decrypting IO uses sync-over-async here only for the sync API)
        DecryptPropertiesIfNeededAsync(entity, CancellationToken.None).GetAwaiter().GetResult();
        return entity;
    }

    public async ValueTask<object> InitializedInstanceAsync(MaterializationInterceptionData materializationData, object entity, CancellationToken cancellationToken = default)
    {
        await DecryptPropertiesIfNeededAsync(entity, cancellationToken).ConfigureAwait(false);
        return entity;
    }

    private async Task DecryptPropertiesIfNeededAsync(object entity, CancellationToken cancellationToken)
    {
        if (entity == null) return;

        var entityType = entity.GetType();
        var stringProperties = entityType
            .GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Where(p => p.PropertyType == typeof(string) && p.CanRead && p.CanWrite);

        foreach (var propertyInfo in stringProperties)
        {
            var attr = propertyInfo.GetCustomAttribute<SensitiveAttribute>();
            if (attr is null) continue;

            var current = propertyInfo.GetValue(entity) as string;
            if (string.IsNullOrWhiteSpace(current)) continue;

            try
            {
                // Attempt to decrypt; if it fails, ignore (value might be plaintext).
                string? decrypted = null;
                if (attr.ProtectionMode == DataProtectionMode.DataProtection)
                {
                    // Use Data Protection unprotect (synchronous API)
                    decrypted = dataProtectionService.Unprotect(current, propertyInfo.Name + "Protection");
                }
                else
                {
                    // Use AES crypto service (async)
                    decrypted = await cryptoService.DecryptAsync(current).ConfigureAwait(false);
                }

                if (decrypted is not null)
                {
                    propertyInfo.SetValue(entity, decrypted);
                }
            }
            catch
            {
                // Decryption failed — leave the value as-is (likely already plaintext).
                // Do not throw because we don't want queries to fail due to unexpected formats.
            }
        }
    }
}
