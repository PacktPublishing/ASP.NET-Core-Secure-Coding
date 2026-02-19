using Microsoft.EntityFrameworkCore;
using SecureDataDemo.Infrastructure.Entities;

namespace SecureDataDemo.Infrastructure.Data;

/// <summary>
/// Database context for the Secure Data Demo application.
/// </summary>
public class SecureDataDbContext : DbContext
{
    public SecureDataDbContext(DbContextOptions<SecureDataDbContext> options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<PaymentDetail> PaymentDetails => Set<PaymentDetail>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Customer entity
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.FullName).IsRequired().HasMaxLength(200);
            entity.Property(c => c.Email).IsRequired().HasMaxLength(200);
            entity.Property(c => c.PhoneNumber).HasMaxLength(50);
            entity.Property(c => c.NationalId).HasMaxLength(100);
            entity.Property(c => c.AddressLine1).HasMaxLength(300);
            entity.Property(c => c.City).HasMaxLength(100);
            entity.Property(c => c.Country).HasMaxLength(100);

            // One-to-many: Customer -> Orders
            entity.HasMany(c => c.Orders)
                  .WithOne(o => o.Customer)
                  .HasForeignKey(o => o.CustomerId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure Order entity
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(o => o.Id);
            entity.Property(o => o.OrderNumber).IsRequired().HasMaxLength(50);
            entity.Property(o => o.TotalAmount).HasPrecision(18, 2);
            entity.Property(o => o.Notes).HasMaxLength(1000);

            // One-to-one: Order -> PaymentDetail
            entity.HasOne(o => o.PaymentDetail)
                  .WithOne(p => p.Order)
                  .HasForeignKey<PaymentDetail>(p => p.OrderId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure PaymentDetail entity
        modelBuilder.Entity<PaymentDetail>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.CardHolderName).IsRequired().HasMaxLength(200);
            entity.Property(p => p.CardNumberLast4).IsRequired().HasMaxLength(4);
            entity.Property(p => p.CardToken).IsRequired().HasMaxLength(500);
            entity.Property(p => p.BillingEmail).IsRequired().HasMaxLength(200);
        });

        // Configure AuditLog entity
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Actor).IsRequired().HasMaxLength(200);
            entity.Property(a => a.Action).IsRequired().HasMaxLength(100);
            entity.Property(a => a.EntityName).IsRequired().HasMaxLength(100);
            entity.Property(a => a.EntityId).IsRequired().HasMaxLength(50);
            entity.Property(a => a.Hash).HasMaxLength(128);
            entity.Property(a => a.PreviousHash).HasMaxLength(128);

            // Index for querying recent audit logs
            entity.HasIndex(a => a.Timestamp);
        });

        // Seed data
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        // Seed Customers
        // TODO: Note that this seed data includes plaintext PII and sensitive information.
        // In a production system, even seed data should be properly encrypted.
        var customers = new[]
        {
            new Customer
            {
                Id = 1,
                FullName = "John Doe",
                Email = "john.doe@example.com",
                PhoneNumber = "+1-555-0101",
                NationalId = "123-45-6789", // SECURITY RISK: SSN in plaintext!
                AddressLine1 = "123 Main Street",
                City = "New York",
                Country = "USA",
                CreatedOn = new DateTime(2024, 1, 15, 10, 0, 0, DateTimeKind.Utc),
                LastUpdatedOn = new DateTime(2024, 1, 15, 10, 0, 0, DateTimeKind.Utc),
                IsAnonymized = false
            },
            new Customer
            {
                Id = 2,
                FullName = "Jane Smith",
                Email = "jane.smith@example.com",
                PhoneNumber = "+1-555-0102",
                NationalId = "987-65-4321", // SECURITY RISK: SSN in plaintext!
                AddressLine1 = "456 Oak Avenue",
                City = "Los Angeles",
                Country = "USA",
                CreatedOn = new DateTime(2024, 2, 20, 14, 30, 0, DateTimeKind.Utc),
                LastUpdatedOn = new DateTime(2024, 2, 20, 14, 30, 0, DateTimeKind.Utc),
                IsAnonymized = false
            },
            new Customer
            {
                Id = 3,
                FullName = "Bob Johnson",
                Email = "bob.johnson@example.com",
                PhoneNumber = "+44-20-7123-4567",
                NationalId = "AB123456C", // SECURITY RISK: National Insurance Number in plaintext!
                AddressLine1 = "789 High Street",
                City = "London",
                Country = "UK",
                CreatedOn = new DateTime(2024, 3, 10, 9, 15, 0, DateTimeKind.Utc),
                LastUpdatedOn = new DateTime(2024, 3, 10, 9, 15, 0, DateTimeKind.Utc),
                IsAnonymized = false
            }
        };

        modelBuilder.Entity<Customer>().HasData(customers);

        // Seed Orders
        var orders = new[]
        {
            new Order
            {
                Id = 1,
                CustomerId = 1,
                OrderNumber = "ORD-2024-001",
                TotalAmount = 149.99m,
                Notes = "Express shipping requested",
                CreatedOn = new DateTime(2024, 1, 16, 11, 0, 0, DateTimeKind.Utc)
            },
            new Order
            {
                Id = 2,
                CustomerId = 1,
                OrderNumber = "ORD-2024-002",
                TotalAmount = 89.50m,
                Notes = null,
                CreatedOn = new DateTime(2024, 2, 5, 15, 20, 0, DateTimeKind.Utc)
            },
            new Order
            {
                Id = 3,
                CustomerId = 2,
                OrderNumber = "ORD-2024-003",
                TotalAmount = 299.99m,
                Notes = "Gift wrap - Birthday card included",
                CreatedOn = new DateTime(2024, 2, 21, 10, 45, 0, DateTimeKind.Utc)
            },
            new Order
            {
                Id = 4,
                CustomerId = 3,
                OrderNumber = "ORD-2024-004",
                TotalAmount = 199.00m,
                Notes = "Customer called about delivery address",
                CreatedOn = new DateTime(2024, 3, 12, 13, 30, 0, DateTimeKind.Utc)
            }
        };

        modelBuilder.Entity<Order>().HasData(orders);

        // Seed PaymentDetails
        // TODO: CRITICAL SECURITY ISSUE - Payment tokens stored in plaintext!
        // These should be encrypted using ASP.NET Core Data Protection or AES.
        var paymentDetails = new[]
        {
            new PaymentDetail
            {
                Id = 1,
                OrderId = 1,
                CardHolderName = "John Doe",
                CardNumberLast4 = "4242",
                CardToken = "tok_visa_4242424242424242", // SECURITY RISK: Token in plaintext!
                BillingEmail = "john.doe@example.com"
            },
            new PaymentDetail
            {
                Id = 2,
                OrderId = 2,
                CardHolderName = "John Doe",
                CardNumberLast4 = "4242",
                CardToken = "tok_visa_4242424242424242", // SECURITY RISK: Token in plaintext!
                BillingEmail = "john.doe@example.com"
            },
            new PaymentDetail
            {
                Id = 3,
                OrderId = 3,
                CardHolderName = "Jane Smith",
                CardNumberLast4 = "1234",
                CardToken = "tok_mastercard_5555555555554444", // SECURITY RISK: Token in plaintext!
                BillingEmail = "jane.smith@example.com"
            },
            new PaymentDetail
            {
                Id = 4,
                OrderId = 4,
                CardHolderName = "Bob Johnson",
                CardNumberLast4 = "8888",
                CardToken = "tok_amex_378282246310005", // SECURITY RISK: Token in plaintext!
                BillingEmail = "bob.johnson@example.com"
            }
        };

        modelBuilder.Entity<PaymentDetail>().HasData(paymentDetails);

        // Seed some initial audit logs
        var auditLogs = new[]
        {
            new AuditLog
            {
                Id = 1,
                Timestamp = new DateTime(2024, 1, 15, 10, 1, 0, DateTimeKind.Utc),
                Actor = "System",
                Action = "CreateCustomer",
                EntityName = "Customer",
                EntityId = "1",
                Details = "{\"FullName\":\"John Doe\",\"Email\":\"john.doe@example.com\"}"
            },
            new AuditLog
            {
                Id = 2,
                Timestamp = new DateTime(2024, 1, 16, 11, 1, 0, DateTimeKind.Utc),
                Actor = "System",
                Action = "CreateOrder",
                EntityName = "Order",
                EntityId = "1",
                Details = "{\"OrderNumber\":\"ORD-2024-001\",\"TotalAmount\":149.99}"
            }
        };

        modelBuilder.Entity<AuditLog>().HasData(auditLogs);
    }
}
