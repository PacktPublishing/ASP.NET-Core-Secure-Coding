# Secure Data Demo - START Version

## ⚠️ IMPORTANT: This is an Intentionally Insecure Starting Point

This project is part of the **"Secure Coding in C# & .NET"** Udemy course, specifically the **Data Security and Compliance** section. 

**This "start" version contains deliberate security vulnerabilities and gaps that will be addressed throughout the course lectures.** Do NOT use this code in production!

## 🎯 Purpose

This demo API manages customers, orders, and payment information to demonstrate:
- Data security fundamentals
- Encryption implementation (AES, Data Protection APIs)
- Compliance requirements (GDPR, CCPA, HIPAA)
- Secure logging and auditing
- Data retention policies

## 🏗️ Architecture

- **SecureDataDemo.Api** - ASP.NET Core Web API (.NET 10)
- **SecureDataDemo.Infrastructure** - EF Core, entities, data access, services

## 📋 Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Any IDE (Visual Studio 2022, VS Code, Rider)

## 🚀 Getting Started

### 1. Clone and Run

```powershell
cd "c:\Users\Trevoir\OneDrive\Courses\Secure Coding in C# and .NET\compliance-demo\start"
dotnet restore
dotnet run --project SecureDataDemo.Api
```

The API will start at:
- HTTPS: `https://localhost:7001`
- HTTP: `http://localhost:5001`

### 2. Database

The application uses **SQLite** for easy setup. The database (`securedata.db`) will be created automatically on first run with seed data.

No manual migration steps needed - EF Core migrations are applied automatically at startup.

### 3. Explore the API

Open your browser to: `https://localhost:7001/swagger` (or check the OpenAPI endpoint)

#### Available Endpoints:

**Customers:**
- `GET /api/customers` - List all customers
- `GET /api/customers/{id}` - Get customer details with orders
- `POST /api/customers` - Create a new customer

**Orders:**
- `GET /api/orders/{id}` - Get order with payment details
- `POST /api/orders` - Create an order with payment

**Audit Logs:**
- `GET /api/auditlogs` - View recent audit entries

**Compliance (Stubs):**
- `GET /api/compliance/me/export` - Export user data (not implemented)
- `DELETE /api/compliance/me` - Right to be forgotten (not implemented)
- `GET /api/compliance/status` - Check compliance features status

## 🔴 Known Security Issues (By Design)

This "start" version has the following **intentional** security problems that are fixed during the course:

### 1. **Data Security Basics**
- ❌ PII (names, emails, phone numbers) stored in **plaintext**
- ❌ National IDs stored **unencrypted** in database
- ❌ Payment card tokens stored in **plaintext**

### 2. **Cryptography**
- ❌ `ICryptoService` uses dummy base64 encoding (not real encryption)
- ❌ `AesCryptoService` is a skeleton with TODOs
- ❌ `IDataProtectionService` not implemented

### 3. **Logging**
- ❌ Controllers log **entire entity objects** including PII
- ❌ Payment tokens appear in application logs
- ❌ No masking or redaction of sensitive fields

### 4. **Auditing**
- ❌ Audit logs contain **full entity JSON** including PII
- ❌ No tamper-proof hash chain
- ❌ No verification of audit trail integrity

### 5. **Compliance**
- ❌ No "Right to Access" (data export) implementation
- ❌ No "Right to be Forgotten" (data deletion/anonymization)
- ❌ No data retention policies
- ❌ No automated cleanup of old data

## 📚 Course Structure

Each lecture in the **Data Security and Compliance** section will address specific TODOs in this codebase:

1. **Data Security Basics** - Understanding the risks of plaintext PII
2. **Introduction to Cryptography in .NET** - Overview of crypto APIs
3. **Implementing AES Encryption in C#** - Complete `AesCryptoService`
4. **Encrypting Sensitive Fields with Data Protection APIs** - Implement `IDataProtectionService`
5. **Compliance Essentials (GDPR, CCPA, HIPAA)** - Implement export and deletion endpoints
6. **Secure Logging and Auditing Principles** - Fix logging to avoid PII leaks
7. **Implementing Secure Logging with ILogger** - Create safe log message templates
8. **Building Audit Trails and Tamper-Proof Logs** - Add hash chain to audit logs
9. **Ensuring Compliance and Data Retention** - Implement `DataRetentionService`

## 🔍 Exploring the Code

Key files to review:

- **Entities** (`SecureDataDemo.Infrastructure/Entities/`)
  - `Customer.cs` - Contains PII fields with TODO comments
  - `PaymentDetail.cs` - Payment token storage
  - `AuditLog.cs` - Audit trail structure

- **Services** (`SecureDataDemo.Infrastructure/Services/`)
  - `ICryptoService.cs` / `DummyCryptoService.cs` - Placeholder crypto
  - `AesCryptoService.cs` - Skeleton for AES implementation
  - `IAuditLogger.cs` / `AuditLoggerService.cs` - Insecure audit logging

- **Controllers** (`SecureDataDemo.Api/Controllers/`)
  - `CustomersController.cs` - Customer CRUD with logging issues
  - `OrdersController.cs` - Order creation with payment handling
  - `ComplianceController.cs` - GDPR/CCPA endpoint stubs

- **Logging** (`SecureDataDemo.Api/Logging/`)
  - `LoggingEvents.cs` - Event IDs and extension methods (to be implemented)

## 🛠️ Development Notes

### Resetting the Database

```powershell
cd SecureDataDemo.Api
Remove-Item securedata.db
dotnet run
```

The database will be recreated with seed data on next startup.

### Running Migrations Manually

```powershell
# Add a new migration
dotnet ef migrations add MigrationName --project SecureDataDemo.Infrastructure --startup-project SecureDataDemo.Api

# Update database
dotnet ef database update --project SecureDataDemo.Infrastructure --startup-project SecureDataDemo.Api
```

## 📖 Seed Data

The database includes sample data:

**Customers:**
- John Doe (USA, SSN: 123-45-6789)
- Jane Smith (USA, SSN: 987-65-4321)
- Bob Johnson (UK, National Insurance: AB123456C)

**Orders:**
- 4 sample orders with payment details

**Audit Logs:**
- Initial system actions

## ⚡ Quick Test

```powershell
# Get all customers
Invoke-RestMethod -Uri "https://localhost:7001/api/customers" -SkipCertificateCheck

# Get customer by ID
Invoke-RestMethod -Uri "https://localhost:7001/api/customers/1" -SkipCertificateCheck

# Check compliance status
Invoke-RestMethod -Uri "https://localhost:7001/api/compliance/status" -SkipCertificateCheck
```

## 📝 License

This is educational code for the Udemy course "Secure Coding in C# & .NET". Feel free to use for learning purposes.

## 🤝 Course Support

If you encounter issues:
1. Check that .NET 10 SDK is installed: `dotnet --version`
2. Ensure all packages restored: `dotnet restore`
3. Try deleting `bin`, `obj`, and `securedata.db` folders and rebuilding
4. Review the course Q&A section

---

**Remember:** This is the intentionally insecure "start" version. The "final" secure version will be created step-by-step during the course! 🎓
