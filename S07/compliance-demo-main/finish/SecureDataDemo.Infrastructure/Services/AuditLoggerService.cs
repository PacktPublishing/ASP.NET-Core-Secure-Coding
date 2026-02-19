using Microsoft.EntityFrameworkCore;
using SecureDataDemo.Infrastructure.Auditing;
using SecureDataDemo.Infrastructure.Data;
using SecureDataDemo.Infrastructure.Entities;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace SecureDataDemo.Infrastructure.Services;

/// <summary>
/// Audit logger implementation - INTENTIONALLY INSECURE for teaching purposes.
/// This implementation has several security problems that will be fixed in lectures.
/// </summary>
public class AuditLoggerService(SecureDataDbContext context) : IAuditLogger
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = false,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    };

    public async Task LogAsync(string actor, string action, string entityName, string entityId, string? entityData = null)
    {
        // TODO: SECURITY ISSUE - Currently serializing entire entity including PII!
        // In the "Secure Logging and Auditing Principles" lecture, we will:
        // 1. Create a sanitized version that excludes sensitive fields
        // 2. Mask or redact PII (e.g., show only last 4 digits of NationalId)
        // 3. Never log payment tokens, passwords, or other secrets

        // Get the last audit log entry to chain with using the same canonical order as verification
        var lastAuditLog = await context.AuditLogs
            .AsNoTracking()
            .Where(a => a.EntityId == entityId && a.EntityName == entityName)
            .OrderByDescending(a => a.Timestamp)
            .ThenByDescending(a => a.Id)
            .FirstOrDefaultAsync();

        var previousHash = lastAuditLog?.Hash;
        var utcNow = DateTime.UtcNow;
        var auditLog = new AuditLog
        {
            Timestamp = utcNow,
            Actor = actor,
            Action = action,
            EntityName = entityName,
            EntityId = entityId,
            Details = entityData ?? string.Empty,
            // TODO: Hash and PreviousHash will be computed in "Building Audit Trails and Tamper-Proof Logs" lecture
            PreviousHash = previousHash,
        };

        auditLog.Hash = ComputeAuditLogHash(auditLog, previousHash ?? string.Empty);

        context.AuditLogs.Add(auditLog);
        await context.SaveChangesAsync();
    }

    public async Task LogCustomerActionAsync(string action, Customer customer)
    {
        string actor = "system"; // In real scenarios, this would be the authenticated user

        // ✅ SECURE: Create safe DTO with hashed sensitive fields
        // This allows us to detect changes without storing actual PII
        var safeDto = new CustomerAuditDto
        {
            CustomerId = customer.Id,
            City = customer.City ?? "Unknown",
            Country = customer.Country ?? "Unknown",
            IsAnonymized = customer.IsAnonymized,
            CreatedOn = customer.CreatedOn,

            // Hash all sensitive fields for change detection
            SensitiveDataFingerprint = new SensitiveDataFingerprint
            {
                EmailHash = ComputeHash(customer.Email),
                PhoneHash = customer.PhoneNumber != null ? ComputeHash(customer.PhoneNumber) : null,
                NationalIdHash = customer.NationalId != null ? ComputeHash(customer.NationalId) : null,
                AddressHash = customer.AddressLine1 != null ? ComputeHash(customer.AddressLine1) : null
            }
        };

        var safeJson = JsonSerializer.Serialize(safeDto, JsonOptions);

        await LogAsync(
            actor: actor,
            action: action,
            entityName: nameof(Customer),
            entityId: customer.Id.ToString(),
            entityData: safeJson
        );
    }

    public async Task LogOrderActionAsync(string action, Order order)
    {
        string actor = "system"; // In real scenarios, this would be the authenticated user

        // ✅ SECURE: Create safe DTO with no PII or payment details
        // Hash notes field since it might contain sensitive information
        var safeDto = new OrderAuditDto
        {
            OrderId = order.Id,
            CustomerId = order.CustomerId,
            OrderNumber = order.OrderNumber,
            TotalAmount = order.TotalAmount,
            HasPaymentDetail = order.PaymentDetail != null,
            HasNotes = !string.IsNullOrEmpty(order.Notes),
            CreatedOn = order.CreatedOn,
            // Hash notes to detect changes without logging potentially sensitive content
            NotesHash = !string.IsNullOrEmpty(order.Notes) ? ComputeHash(order.Notes) : null
        };

        var safeJson = JsonSerializer.Serialize(safeDto, JsonOptions);

        await LogAsync(
            actor: actor,
            action: action,
            entityName: nameof(Order),
            entityId: order.Id.ToString(),
            entityData: safeJson
        );
    }

    public async Task LogPaymentActionAsync(string action, PaymentDetail paymentDetail)
    {
        string actor = "system"; // In real scenarios, this would be the authenticated user

        // ✅ SECURE: Never log CardToken - only hash it for change detection
        // This is CRITICAL for PCI-DSS compliance
        var safeDto = new PaymentAuditDto
        {
            OrderId = paymentDetail.OrderId,
            CardLast4 = paymentDetail.CardNumberLast4,
            CardHolderName = paymentDetail.CardHolderName,
            PaymentMethod = "Card",
            // Hash the token to detect if it changes, but never log the actual token
            CardTokenHash = ComputeHash(paymentDetail.CardToken)
        };

        var safeJson = JsonSerializer.Serialize(safeDto, JsonOptions);

        await LogAsync(
            actor: actor,
            action: action,
            entityName: nameof(PaymentDetail),
            entityId: paymentDetail.OrderId.ToString(),
            entityData: safeJson
        );
    }

    public async Task<AuditLogVerificationResult> VerifyEntityAuditLogIntegrityAsync(
    string entityName,
    string entityId)
    {
        var result = new AuditLogVerificationResult();

        // IMPORTANT: verify in the same logical order used when hashes were created.
        // Timestamp first, Id as a stable tiebreaker.
        var logs = await context.AuditLogs
            .AsNoTracking()
            .Where(a => a.EntityName == entityName && a.EntityId == entityId)
            .OrderBy(a => a.Timestamp)
            .ThenBy(a => a.Id)
            .ToListAsync();

        result.TotalRecordsChecked = logs.Count;

        if (logs.Count == 0)
        {
            result.IsValid = true;
            AddEntitySummary(result, entityName, entityId);
            return result;
        }

        // Canonical genesis rule: PreviousHash must be null or empty on the first record.
        // If you want a sentinel like "GENESIS" or "0", enforce that instead.
        string expectedPreviousHash = string.Empty;

        foreach (var log in logs)
        {
            var failures = new List<string>();

            // 1) Chain verification: stored PreviousHash must equal expectedPreviousHash
            var storedPrev = NormalizeHashNullable(log.PreviousHash);

            if (storedPrev != expectedPreviousHash)
            {
                failures.Add(
                    $"Hash chain broken. Expected PreviousHash='{expectedPreviousHash}', found '{storedPrev}'.");
            }

            // 2) Content verification: recompute hash deterministically using EXPECTED previous hash
            // (not the stored prev, which may be tampered).
            var computedHash = ComputeAuditLogHash(log, expectedPreviousHash);

            if (!FixedTimeEqualsHex(log.Hash, computedHash))
            {
                failures.Add(
                    $"Hash mismatch. Stored='{log.Hash}', Computed='{computedHash}'.");
            }

            if (failures.Count > 0)
            {
                result.InvalidRecordsCount++;
                result.IntegrityViolations.Add(
                    $"{entityName}:{entityId} - Record Id {log.Id}: {string.Join(" ", failures)}");
            }

            // Move the chain forward using the STORED hash (the chain is defined by what is stored).
            // Even if it's invalid, continue so you can report all downstream issues.
            expectedPreviousHash = NormalizeHashNullable(log.Hash);
        }

        result.IsValid = result.InvalidRecordsCount == 0;
        AddEntitySummary(result, entityName, entityId);
        return result;
    }

    private static void AddEntitySummary(AuditLogVerificationResult result, string entityName, string entityId)
    {
        var key = $"{entityName}:{entityId}";
        result.EntitySummaries[key] = new EntityVerificationSummary
        {
            EntityName = entityName,
            EntityId = entityId,
            RecordsChecked = result.TotalRecordsChecked,
            IsValid = result.IsValid,
            Violations = result.IntegrityViolations
        };
    }

    private static string NormalizeHashNullable(string? hash)
        => string.IsNullOrWhiteSpace(hash) ? string.Empty : hash.Trim().ToLowerInvariant();

    /// <summary>
    /// Constant-time compare (hex strings). Prevents timing leaks if you ever expose verification as an API.
    /// </summary>
    private static bool FixedTimeEqualsHex(string? a, string? b)
    {
        a = NormalizeHashNullable(a);
        b = NormalizeHashNullable(b);

        if (a.Length != b.Length) return false;

        // constant-time compare
        var diff = 0;
        for (int i = 0; i < a.Length; i++)
            diff |= a[i] ^ b[i];

        return diff == 0;
    }

    /// <summary>
    /// Computes the cryptographic hash for an audit log entry.
    /// Hash includes all fields to detect any tampering.
    /// </summary>
    private static string ComputeAuditLogHash(AuditLog log, string expectedPreviousHash)
    {
        // IMPORTANT:
        // - Do NOT include log.Hash in the material
        // - Do NOT include log.PreviousHash from DB (use expectedPreviousHash instead)
        // - Normalize Timestamp (e.g., ISO 8601 "O")
        // - Normalize Details (prefer a canonical JSON representation if possible)

        var material = string.Join("|",
            expectedPreviousHash,
            log.Timestamp,
            log.Actor ?? string.Empty,
            log.Action ?? string.Empty,
            log.EntityName ?? string.Empty,
            log.EntityId ?? string.Empty,
            log.Details ?? string.Empty
        );

        return ComputeHash(material);
    }


    /// <summary>
    /// Computes SHA-256 hash of a value for change detection and tamper-proofing.
    /// This allows tracking modifications without storing actual sensitive data.
    /// 
    /// Benefits:
    /// - Detects if sensitive data was changed (hash comparison)
    /// - Prevents PII exposure in audit logs
    /// - Meets compliance requirements (GDPR, PCI-DSS)
    /// - One-way function (cannot reverse to get original value)
    /// </summary>
    /// <param name="value">Value to hash</param>
    /// <returns>Lowercase hexadecimal SHA-256 hash</returns>
    private static string ComputeHash(string value)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;

        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(value));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
