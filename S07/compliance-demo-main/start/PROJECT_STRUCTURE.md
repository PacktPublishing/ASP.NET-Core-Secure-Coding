# SecureDataDemo - Project Structure

## Solution Overview

```
SecureDataDemo.sln
├── SecureDataDemo.Api/                      # ASP.NET Core Web API
│   ├── Controllers/
│   │   ├── CustomersController.cs           # Customer CRUD operations
│   │   ├── OrdersController.cs              # Order management
│   │   ├── AuditLogsController.cs           # View audit logs
│   │   └── ComplianceController.cs          # GDPR/CCPA endpoints (stubs)
│   ├── Models/                              # DTOs
│   │   ├── CustomerListDto.cs
│   │   ├── CustomerDetailDto.cs
│   │   ├── CreateCustomerDto.cs
│   │   ├── OrderDetailDto.cs
│   │   ├── CreateOrderDto.cs
│   │   ├── PaymentDetailDto.cs
│   │   └── AuditLogDto.cs
│   ├── Logging/
│   │   └── LoggingEvents.cs                 # Logging constants and helpers
│   ├── Program.cs                           # App configuration & DI
│   └── appsettings.json                     # Configuration
│
└── SecureDataDemo.Infrastructure/           # Data & Business Logic
    ├── Entities/
    │   ├── Customer.cs                      # Customer entity (PII in plaintext)
    │   ├── Order.cs                         # Order entity
    │   ├── PaymentDetail.cs                 # Payment info (unencrypted)
    │   └── AuditLog.cs                      # Audit trail
    ├── Data/
    │   └── SecureDataDbContext.cs           # EF Core context with seed data
    ├── Services/
    │   ├── ICryptoService.cs                # Crypto interface
    │   ├── DummyCryptoService.cs            # Insecure placeholder (base64)
    │   ├── AesCryptoService.cs              # AES skeleton (TODO)
    │   ├── IDataProtectionService.cs        # Data protection interface
    │   ├── DataProtectionService.cs         # Data protection skeleton (TODO)
    │   ├── IAuditLogger.cs                  # Audit logger interface
    │   ├── AuditLoggerService.cs            # Audit implementation (logs PII)
    │   └── DataRetentionService.cs          # Retention skeleton (TODO)
    └── Migrations/
        └── 20251209034454_InitialCreate.cs  # Initial DB schema
```

## Key Features (Intentionally Insecure)

### ✅ Working Features
- ✅ SQLite database with automatic migrations
- ✅ RESTful API with controllers
- ✅ Seed data (3 customers, 4 orders, payment details)
- ✅ Basic audit logging
- ✅ DTO pattern for API responses
- ✅ Structured logging with ILogger

### ❌ Security Gaps (To Be Fixed)
- ❌ PII stored in plaintext (Customer.NationalId, etc.)
- ❌ Payment tokens unencrypted (PaymentDetail.CardToken)
- ❌ Excessive logging (full entities with sensitive data)
- ❌ No encryption services implemented
- ❌ No GDPR/CCPA compliance features
- ❌ No data retention policies
- ❌ Audit trail not tamper-proof

## Endpoints

### Customers
- `GET /api/customers` - List all customers
- `GET /api/customers/{id}` - Get customer with orders
- `POST /api/customers` - Create customer

### Orders
- `GET /api/orders/{id}` - Get order with payment
- `POST /api/orders` - Create order with payment

### Audit Logs
- `GET /api/auditlogs?limit=50` - Get recent audit entries

### Compliance (Stubs)
- `GET /api/compliance/status` - Check compliance status
- `GET /api/compliance/me/export` - Export data (501 Not Implemented)
- `DELETE /api/compliance/me` - Right to be forgotten (501 Not Implemented)

## Technologies

- **.NET 10** - Latest framework
- **ASP.NET Core** - Web API
- **Entity Framework Core 10.0** - ORM
- **SQLite** - Database
- **System.Text.Json** - JSON serialization

## Database Schema

### Customers Table
- Stores PII: FullName, Email, PhoneNumber, NationalId, Address
- Compliance fields: IsAnonymized, DeletedOn

### Orders Table
- Links to Customer
- Retention field: ArchivedOn

### PaymentDetails Table
- One-to-one with Order
- **SECURITY ISSUE**: CardToken in plaintext

### AuditLogs Table
- Tracks actions with timestamps
- **SECURITY ISSUE**: Full entity JSON in Details
- **MISSING**: Hash, PreviousHash (not computed yet)

## Course Progression

Each lecture will address specific TODOs:

1. **Data Security Basics** → Identify PII and security risks
2. **Introduction to Cryptography** → Overview of .NET crypto APIs
3. **Implementing AES Encryption** → Complete `AesCryptoService`
4. **Data Protection APIs** → Implement `DataProtectionService`
5. **Compliance Essentials** → Implement export/deletion endpoints
6. **Secure Logging Principles** → Identify logging issues
7. **Implementing Secure Logging** → Fix logging to avoid PII leaks
8. **Audit Trails** → Add hash chain to audit logs
9. **Data Retention** → Implement `DataRetentionService`

## Testing the API

```powershell
# List customers
Invoke-RestMethod -Uri "http://localhost:5132/api/customers"

# Get customer details
Invoke-RestMethod -Uri "http://localhost:5132/api/customers/1"

# Get order with payment
Invoke-RestMethod -Uri "http://localhost:5132/api/orders/1"

# Check compliance status
Invoke-RestMethod -Uri "http://localhost:5132/api/compliance/status"

# View audit logs
Invoke-RestMethod -Uri "http://localhost:5132/api/auditlogs?limit=10"
```

## Seed Data Summary

**Customers:**
- John Doe (USA, SSN: 123-45-6789) - 2 orders
- Jane Smith (USA, SSN: 987-65-4321) - 1 order
- Bob Johnson (UK, NIN: AB123456C) - 1 order

**Orders:**
- ORD-2024-001: $149.99 (John Doe, Visa •••4242)
- ORD-2024-002: $89.50 (John Doe, Visa •••4242)
- ORD-2024-003: $299.99 (Jane Smith, MC •••1234)
- ORD-2024-004: $199.00 (Bob Johnson, Amex •••8888)

## Development Notes

- Database auto-created on first run
- No authentication/authorization (intentional for demo simplicity)
- Logging level: Information (shows SQL queries)
- Runs on port 5132 (HTTP) by default
