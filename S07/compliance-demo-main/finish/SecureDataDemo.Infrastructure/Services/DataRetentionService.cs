using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SecureDataDemo.Infrastructure.Data;
using SecureDataDemo.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace SecureDataDemo.Infrastructure.Services;

/// <summary>
/// Background service for applying data retention policies.
/// This is a skeleton implementation with TODOs for students to complete.
/// </summary>
public class DataRetentionService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<DataRetentionService> _logger;
    private readonly IConfiguration _configuration;
    private readonly TimeSpan _runInterval;

    public DataRetentionService(
        IServiceProvider serviceProvider,
        ILogger<DataRetentionService> logger,
        IConfiguration configuration)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
        _configuration = configuration;

        // Read run interval from configuration, default to 24 hours
        var intervalHours = Convert.ToInt32(_configuration["DataRetention:RunIntervalHours"]);
        _runInterval = TimeSpan.FromHours(intervalHours);
    }

    // TODO: Implement retention rules: archive or anonymize orders older than X years,
    // delete PII when not required by law.
    // 
    // This service should be registered as a background service (IHostedService) and:
    // 1. Run on a schedule (e.g., daily at midnight)
    // 2. Apply retention policies based on configuration:
    //    - GDPR: Personal data should not be kept longer than necessary
    //    - Different retention periods for different data types:
    //      * Customer PII: Delete/anonymize after account closure + retention period
    //      * Order data: Keep for accounting/tax purposes (e.g., 7 years)
    //      * Payment data: Delete immediately after retention period (e.g., 1 year for disputes)
    //      * Audit logs: Keep for compliance period (e.g., 7 years) but anonymize PII
    // 3. Handle exceptions:
    //    - Legal holds (data involved in litigation cannot be deleted)
    //    - Tax/accounting requirements
    //    - Active disputes or investigations
    // 
    // Example retention policies to implement:
    // 
    // Policy 1: Anonymize inactive customers after 3 years
    // - Find customers with no orders in last 3 years
    // - Set IsAnonymized = true
    // - Replace PII with anonymized values
    // 
    // Policy 2: Archive old orders
    // - Find orders older than 7 years
    // - Set ArchivedOn = DateTime.UtcNow
    // - Move to archive storage or mark for reduced access
    // 
    // Policy 3: Delete old payment details
    // - Find payment details older than 1 year
    // - Delete or encrypt with one-way hash
    // 
    // Policy 4: Clean up audit logs
    // - Find audit logs older than 7 years
    // - Anonymize actor and PII in Details field
    // - Keep statistical/analytical data
    // 
    // Implementation approach:
    // public class DataRetentionService : BackgroundService
    // {
    //     protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    //     {
    //         while (!stoppingToken.IsCancellationRequested)
    //         {
    //             await ApplyRetentionPoliciesAsync();
    //             await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
    //         }
    //     }
    // }

    public async Task ApplyRetentionPoliciesAsync()
    {
        // TODO: Implement retention policy logic

        _logger.LogInformation("Starting data retention policy application at {Time}", DateTime.UtcNow);

        using var scope = _serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<SecureDataDbContext>();

        var policiesApplied = 0;

        // Policy 1: Anonymize inactive customers
        policiesApplied += await AnonymizeInactiveCustomersAsync(dbContext);

        // Policy 2: Archive old orders
        policiesApplied += await ArchiveOldOrdersAsync(dbContext);

        // Policy 3: Delete old payment details
        policiesApplied += await DeleteOldPaymentDetailsAsync(dbContext);

        // Policy 4: Clean up audit logs
        policiesApplied += await CleanUpAuditLogsAsync(dbContext);

        _logger.LogInformation(
            "Data retention policies completed at {Time}. Total records processed: {Count}",
            DateTime.UtcNow,
            policiesApplied);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Data Retention Service started. Running every {Interval} hours.", _runInterval.TotalHours);

        // Wait a bit before starting to allow app to fully initialize
        await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ApplyRetentionPoliciesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error applying data retention policies");
            }

            await Task.Delay(_runInterval, stoppingToken);
        }
    }

    // TODO: Add helper methods:
    /// <summary>
    /// Policy 1: Anonymize customers with no activity for the configured period.
    /// GDPR compliance: Personal data should not be kept longer than necessary.
    /// </summary>
    private async Task<int> AnonymizeInactiveCustomersAsync(SecureDataDbContext dbContext)
    {
        var inactivityYears = Convert.ToInt32(_configuration["DataRetention:InactiveCustomerYears"] ?? "3");
        var cutoffDate = DateTime.UtcNow.AddYears(-inactivityYears);

        _logger.LogDebug("Checking for inactive customers (no orders since {Date})", cutoffDate);

        var inactiveCustomers = await dbContext.Customers
            .Include(c => c.Orders)
            .Where(c => !c.IsAnonymized &&
                       c.DeletedOn == null &&
                       !c.Orders.Any(o => o.CreatedOn > cutoffDate))
            .ToListAsync();

        foreach (var customer in inactiveCustomers)
        {
            // Check for legal holds
            if (IsLegalHold(customer))
            {
                _logger.LogInformation("Skipping anonymization for Customer {Id} due to legal hold", customer.Id);
                continue;
            }

            // Anonymize PII
            customer.FullName = $"Anonymized User {customer.Id}";
            customer.Email = $"anonymized{customer.Id}@deleted.local";
            customer.PhoneNumber = null;
            customer.NationalId = null;
            customer.AddressLine1 = null;
            customer.City = null;
            customer.Country = null;
            customer.IsAnonymized = true;
            customer.LastUpdatedOn = DateTime.UtcNow;

            _logger.LogInformation("Anonymized inactive Customer {Id}", customer.Id);
        }

        if (inactiveCustomers.Count > 0)
        {
            await dbContext.SaveChangesAsync();
        }

        return inactiveCustomers.Count;
    }

    /// <summary>
    /// Policy 2: Archive orders older than the configured retention period.
    /// Accounting/tax requirements: Keep for 7 years by default.
    /// </summary>
    private async Task<int> ArchiveOldOrdersAsync(SecureDataDbContext dbContext)
    {
        var retentionYears = Convert.ToInt32(_configuration["DataRetention:OrderArchiveYears"] ?? "7");
        var cutoffDate = DateTime.UtcNow.AddYears(-retentionYears);

        _logger.LogDebug("Checking for orders older than {Date} for archival", cutoffDate);

        var oldOrders = await dbContext.Orders
            .Where(o => o.ArchivedOn == null && o.CreatedOn < cutoffDate)
            .ToListAsync();

        foreach (var order in oldOrders)
        {
            order.ArchivedOn = DateTime.UtcNow;
            // In a real system, you might move data to cold storage here
            _logger.LogInformation("Archived Order {Id} (created {CreatedOn})", order.Id, order.CreatedOn);
        }

        if (oldOrders.Count > 0)
        {
            await dbContext.SaveChangesAsync();
        }

        return oldOrders.Count;
    }

    /// <summary>
    /// Policy 3: Delete payment details older than the configured retention period.
    /// Payment data retention: Keep for dispute resolution (1 year by default).
    /// PCI-DSS compliance: Minimize storage of sensitive payment data.
    /// </summary>
    private async Task<int> DeleteOldPaymentDetailsAsync(SecureDataDbContext dbContext)
    {
        var retentionYears = Convert.ToInt32(_configuration["DataRetention:PaymentDetailsRetentionYears"] ?? "1");
        var cutoffDate = DateTime.UtcNow.AddYears(-retentionYears);

        _logger.LogDebug("Checking for payment details older than {Date} for deletion", cutoffDate);

        var oldPaymentDetails = await dbContext.PaymentDetails
            .Include(pd => pd.Order)
            .Where(pd => pd.Order.CreatedOn < cutoffDate)
            .ToListAsync();

        foreach (var paymentDetail in oldPaymentDetails)
        {
            // Check if order is involved in active dispute or legal hold
            if (IsActiveDispute(paymentDetail.Order))
            {
                _logger.LogInformation(
                    "Skipping deletion of PaymentDetail {Id} due to active dispute on Order {OrderId}",
                    paymentDetail.Id,
                    paymentDetail.OrderId);
                continue;
            }

            _logger.LogInformation(
                "Deleting PaymentDetail {Id} for Order {OrderId} (created {CreatedOn})",
                paymentDetail.Id,
                paymentDetail.OrderId,
                paymentDetail.Order.CreatedOn);

            dbContext.PaymentDetails.Remove(paymentDetail);
        }

        if (oldPaymentDetails.Count > 0)
        {
            await dbContext.SaveChangesAsync();
        }

        return oldPaymentDetails.Count;
    }

    /// <summary>
    /// Policy 4: Anonymize PII in old audit logs while preserving statistical data.
    /// Compliance: Keep audit logs for 7 years but anonymize personal information.
    /// </summary>
    private async Task<int> CleanUpAuditLogsAsync(SecureDataDbContext dbContext)
    {
        var retentionYears = Convert.ToInt32(_configuration["DataRetention:AuditLogRetentionYears"] ?? "7");
        var anonymizationYears = Convert.ToInt32(_configuration["DataRetention:AuditLogAnonymizationYears"] ?? "2");

        // Delete very old audit logs
        var deleteCutoffDate = DateTime.UtcNow.AddYears(-retentionYears);

        // Anonymize moderately old audit logs
        var anonymizeCutoffDate = DateTime.UtcNow.AddYears(-anonymizationYears);

        _logger.LogDebug(
            "Checking audit logs: deleting before {DeleteDate}, anonymizing before {AnonymizeDate}",
            deleteCutoffDate,
            anonymizeCutoffDate);

        // Delete very old logs
        var veryOldLogs = await dbContext.AuditLogs
            .Where(log => log.Timestamp < deleteCutoffDate)
            .ToListAsync();

        foreach (var log in veryOldLogs)
        {
            _logger.LogInformation("Deleting AuditLog {Id} (timestamp {Timestamp})", log.Id, log.Timestamp);
            dbContext.AuditLogs.Remove(log);
        }

        // Anonymize PII in moderately old logs
        var oldLogs = await dbContext.AuditLogs
            .Where(log => log.Timestamp < anonymizeCutoffDate &&
                         log.Timestamp >= deleteCutoffDate &&
                         !log.Actor.StartsWith("Anonymized"))
            .ToListAsync();

        foreach (var log in oldLogs)
        {
            // Anonymize actor
            log.Actor = $"AnonymizedUser_{log.Id}";

            // Anonymize PII in Details field (basic approach - replace common PII patterns)
            log.Details = AnonymizePiiInJson(log.Details);

            _logger.LogInformation("Anonymized AuditLog {Id} (timestamp {Timestamp})", log.Id, log.Timestamp);
        }

        if (veryOldLogs.Count > 0 || oldLogs.Count > 0)
        {
            await dbContext.SaveChangesAsync();
        }

        return veryOldLogs.Count + oldLogs.Count;
    }

    /// <summary>
    /// Check if a customer's data is under legal hold.
    /// Data involved in litigation or investigations cannot be deleted.
    /// </summary>
    private bool IsLegalHold(Customer customer)
    {
        // TODO: Implement actual legal hold checking logic
        // In a real system, this would check:
        // - Legal hold table/flag in database
        // - Integration with legal/compliance system
        // - Active litigation cases
        // - Regulatory investigations

        // For now, check if there's a configuration flag or database field
        // This is a placeholder implementation
        return false;
    }

    /// <summary>
    /// Check if an order is involved in an active dispute.
    /// Payment data for disputed transactions must be retained.
    /// </summary>
    private bool IsActiveDispute(Order order)
    {
        // TODO: Implement actual dispute checking logic
        // In a real system, this would check:
        // - Dispute/chargeback status in payment system
        // - Customer support ticket system
        // - Fraud investigation status

        // For now, check notes field for dispute-related keywords (basic approach)
        if (!string.IsNullOrEmpty(order.Notes))
        {
            var disputeKeywords = new[] { "dispute", "chargeback", "investigation", "fraud", "legal" };
            return disputeKeywords.Any(keyword =>
                order.Notes.Contains(keyword, StringComparison.OrdinalIgnoreCase));
        }

        return false;
    }

    /// <summary>
    /// Anonymize PII in JSON strings (basic pattern-based approach).
    /// In production, use more sophisticated JSON parsing and field-specific anonymization.
    /// </summary>
    private string AnonymizePiiInJson(string json)
    {
        if (string.IsNullOrEmpty(json))
        {
            return json;
        }

        // Replace common PII patterns (email, phone, names)
        // This is a basic approach - in production, parse JSON and anonymize specific fields
        json = System.Text.RegularExpressions.Regex.Replace(
            json,
            @"\b[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Z|a-z]{2,}\b",
            "***@anonymized.local");

        json = System.Text.RegularExpressions.Regex.Replace(
            json,
            @"\b\d{3}[-.]?\d{3}[-.]?\d{4}\b",
            "***-***-****");

        return json;
    }
}
