namespace SecureDataDemo.Infrastructure.Services;

/// <summary>
/// Background service for applying data retention policies.
/// This is a skeleton implementation with TODOs for students to complete.
/// </summary>
public class DataRetentionService
{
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

    public Task ApplyRetentionPoliciesAsync()
    {
        // TODO: Implement retention policy logic
        
        throw new NotImplementedException(
            "Data retention policies not yet implemented. " +
            "This will be completed in the 'Ensuring Compliance and Data Retention' lecture.");
    }

    // TODO: Add helper methods:
    // - Task AnonymizeInactiveCustomersAsync()
    // - Task ArchiveOldOrdersAsync()
    // - Task DeleteOldPaymentDetailsAsync()
    // - Task CleanUpAuditLogsAsync()
    // - bool IsLegalHold(Customer customer) - check if data cannot be deleted
}
