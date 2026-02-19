# InsecureShop.API - Project Scaffold Summary

## ✅ Project Successfully Created

An intentionally insecure ASP.NET Core Web API project has been scaffolded for educational secure coding training.

---

## 📁 Project Structure

```
InsecureShop.API/
├── Controllers/
│   ├── AuthController.cs              # Login, registration (weak auth)
│   ├── ProductsController.cs          # CRUD operations (SQL injection)
│   └── OrdersController.cs            # Order management (broken access control)
├── Models/
│   ├── User.cs                        # User entity with weak password storage
│   ├── Product.cs                     # Product entity
│   └── Order.cs                       # Order and OrderItem entities
├── Data/
│   ├── ShopDbContext.cs              # Entity Framework DbContext
│   └── SeedData.cs                    # Seeded test data with SHA1 hashes
├── Services/
│   ├── IAuthenticationService.cs      # Authentication interface
│   └── AuthenticationService.cs       # Insecure authentication implementation
├── Program.cs                         # Application entry point (hardcoded secrets)
├── appsettings.json                   # Configuration
├── appsettings.Development.json       # Development config
├── InsecureShop.API.csproj           # Project file
├── InsecureShop.sln                   # Solution file
├── README.md                          # Educational documentation
├── .gitignore                         # Git ignore rules
└── [bin/obj]                          # Build outputs

```

---

## 🔒 Intentional Security Vulnerabilities

### 1. **Authentication & Identity (OWASP A07)**
- ✓ Custom authentication mechanism (no industry standards)
- ✓ Plaintext password comparison
- ✓ Base64 "token" generation (not a proper JWT)
- **Location:** [AuthController.cs](Controllers/AuthController.cs), [AuthenticationService.cs](Services/AuthenticationService.cs)

### 2. **Cryptographic Failures (OWASP A02)**
- ✓ SHA1 hashing (cryptographically broken)
- ✓ Hardcoded API secret in [Program.cs](Program.cs)
- ✓ No salt for password hashing
- **Location:** [AuthController.cs](Controllers/AuthController.cs#L43), [SeedData.cs](Data/SeedData.cs#L19), [Program.cs](Program.cs#L20)

### 3. **Injection (OWASP A03)**
- ✓ SQL Injection via string concatenation in queries
- ✓ Vulnerable endpoints:
  - `ProductsController.Delete()` - Raw SQL with ID
  - `ProductsController.Search()` - Raw SQL with search term
  - `AuthController.Login()` - Raw SQL with username
  - `OrdersController.CreateOrder()` - Raw SQL with product/user IDs
- **Location:** [ProductsController.cs](Controllers/ProductsController.cs#L75), [AuthController.cs](Controllers/AuthController.cs#L31), [OrdersController.cs](Controllers/OrdersController.cs#L80)

### 4. **Broken Access Control (OWASP A01)**
- ✓ No authorization checks on most endpoints
- ✓ Unauthenticated access to:
  - All product CRUD operations
  - All order CRUD operations
  - User order retrieval with any user ID
- ✓ Ability to view/modify other users' data
- **Location:** All controller endpoints lack `[Authorize]` attributes

### 5. **Input Validation (OWASP A03)**
- ✓ No validation decorators on request models
- ✓ Direct acceptance of user input
- ✓ No length limits or format validation
- **Location:** [ProductsController.cs](Controllers/ProductsController.cs#L68), [OrdersController.cs](Controllers/OrdersController.cs#L65)

### 6. **Sensitive Data Logging (OWASP A09)**
- ✓ Passwords logged during authentication
- ✓ Tokens logged in plaintext
- ✓ User emails and sensitive info in logs
- ✓ Password hashes logged during registration
- **Location:** [AuthController.cs](Controllers/AuthController.cs#L29, #L44, #L47), [AuthenticationService.cs](Services/AuthenticationService.cs#L18, #L21)

---

## 🚀 Build & Run Status

### Build Result
✅ **SUCCESS** - Project builds without errors

```
InsecureShop.API net10.0 succeeded
Build succeeded with 2 warning(s)
```

### Test Users (Seeded Data)

| Username | Password | Email | Role |
|----------|----------|-------|------|
| admin | admin | admin@insecureshop.com | Admin |
| user1 | 1 | user1@insecureshop.com | User |
| user2 | password | user2@insecureshop.com | User |

**⚠️ Passwords stored as SHA1 hashes (insecure)**

### Sample Products

1. **Laptop** - $1,299.99 (10 in stock)
2. **Mouse** - $29.99 (50 in stock)
3. **Keyboard** - $79.99 (25 in stock)
4. **Monitor** - $499.99 (5 in stock)

---

## 📋 API Endpoints

### Authentication
- `POST /api/auth/login` - Login (vulnerable)
- `POST /api/auth/register` - Register new user (weak security)

### Products
- `GET /api/products` - List all (no auth required)
- `GET /api/products/{id}` - Get single product (no auth required)
- `POST /api/products` - Create (no auth required)
- `PUT /api/products/{id}` - Update (no auth required)
- `DELETE /api/products/{id}` - Delete (SQL injection risk)
- `GET /api/products/search?term=` - Search (SQL injection risk)

### Orders
- `GET /api/orders` - List all orders (anyone can view)
- `GET /api/orders/{id}` - Get specific order (broken access control)
- `POST /api/orders` - Create order (no auth required)
- `PUT /api/orders/{id}/status` - Update status (broken access control)
- `DELETE /api/orders/{id}` - Delete order (no auth required)
- `GET /api/orders/user/{userId}` - Get user orders (can access any user)

---

## 🛠️ Technologies Used

- **.NET 10** - Target framework
- **ASP.NET Core** - Web API framework
- **Entity Framework Core 9.0** - ORM
- **SQL Server** - Database (uses LocalDB by default)
- **Swashbuckle** - Swagger/OpenAPI documentation

---

## 🎓 Educational Use Cases

1. **Vulnerability Identification** - Analyze code to find OWASP vulnerabilities
2. **Secure Code Review** - Practice reviewing insecure patterns
3. **Remediation Training** - Fix vulnerabilities with AI assistance
4. **Security Awareness** - Understand impact of poor practices
5. **Testing Skills** - Test for security issues in working code

---

## ⚠️ Important Notes

- **DO NOT DEPLOY** this application to any production or internet-facing environment
- **FOR EDUCATION ONLY** - This is a training tool, not production code
- **NO SECURITY UPDATES** - This project intentionally retains vulnerabilities
- **LOCAL USE RECOMMENDED** - Only run locally in development environments

---

## 🔧 Next Steps for Training

1. **Run the application** locally for testing
2. **Review the code** systematically for vulnerabilities
3. **Document findings** using OWASP references
4. **Create fixes** and implement secure versions
5. **Test remediated code** for functionality and security
6. **Compare** original vs. fixed implementations

---

## 📚 Resources

- OWASP Top 10 2021: https://owasp.org/Top10/
- Microsoft Security Guidance: https://docs.microsoft.com/security/
- CWE/SANS Top 25: https://cwe.mitre.org/top25/
- OWASP Cheat Sheets: https://cheatsheetseries.owasp.org/

---

**Project Created:** January 22, 2026  
**Status:** Ready for educational use  
**Visibility:** Private - Local development only
