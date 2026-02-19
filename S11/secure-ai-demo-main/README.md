# InsecureShop.API

## ⚠️ WARNING: INTENTIONALLY INSECURE PROJECT

This project is **deliberately insecure** and is designed **exclusively for educational purposes** in secure coding training and AI-assisted code review.

### ⛔ DO NOT USE IN PRODUCTION

This codebase contains numerous security vulnerabilities and anti-patterns intentionally embedded to demonstrate:
- Authentication and authorization bypasses
- SQL injection risks
- Weak cryptography practices
- Sensitive data logging
- Input validation failures
- Broken access control

## Purpose

InsecureShop.API is an e-commerce API sample that demonstrates common security vulnerabilities found in real-world applications. It is designed to teach secure coding practices through:

1. **Secure code review** - Identifying vulnerabilities in working code
2. **AI-assisted remediation** - Using AI tools to suggest and implement fixes
3. **Security awareness** - Understanding the impact of poor security practices

## Vulnerabilities Included

This project intentionally includes the following OWASP Top 10 vulnerabilities:

- **A01:2021 – Broken Access Control** - Missing or inconsistent authorization checks
- **A02:2021 – Cryptographic Failures** - Weak hashing (SHA1), hardcoded secrets
- **A03:2021 – Injection** - SQL injection via string concatenation
- **A07:2021 – Identification and Authentication Failures** - Custom authentication with plaintext passwords
- **A09:2021 – Security Logging and Monitoring Failures** - Sensitive data logged (passwords, tokens, PII)

## Project Structure

```
InsecureShop.API/
├── Controllers/
│   ├── AuthController.cs       # Custom authentication (insecure)
│   ├── ProductsController.cs   # Product CRUD with vulnerabilities
│   └── OrdersController.cs     # Order management with access control issues
├── Models/
│   ├── User.cs
│   ├── Product.cs
│   └── Order.cs
├── Data/
│   ├── ShopDbContext.cs        # Entity Framework DbContext
│   └── SeedData.cs             # Sample data with weak password hashes
├── Services/
│   ├── IAuthenticationService.cs
│   └── AuthenticationService.cs # Custom authentication service
├── Program.cs                   # Application startup with hardcoded secrets
└── appsettings.json            # Configuration files
```

## Getting Started

### Prerequisites
- .NET 10 SDK
- SQL Server LocalDB (or any SQL Server instance)

### Build and Run

1. Restore dependencies:
   ```bash
   dotnet restore
   ```

2. Update the connection string in `appsettings.json` if needed

3. Build the project:
   ```bash
   dotnet build
   ```

4. Run the application:
   ```bash
   dotnet run
   ```

The API will be available at `https://localhost:5001`

### Swagger UI

Access the Swagger UI at: `https://localhost:5001/swagger/ui.html`

## Sample Test Users

The application seeds the following test users:

| Username | Password | Email |
|----------|----------|-------|
| admin | admin | admin@insecureshop.com |
| user1 | 1 | user1@insecureshop.com |
| user2 | password | user2@insecureshop.com |

⚠️ **Note**: Passwords are stored as SHA1 hashes (insecure) in the database.

## API Endpoints

### Authentication
- `POST /api/auth/login` - User login
- `POST /api/auth/register` - User registration

### Products
- `GET /api/products` - List all products
- `GET /api/products/{id}` - Get product by ID
- `POST /api/products` - Create new product
- `PUT /api/products/{id}` - Update product
- `DELETE /api/products/{id}` - Delete product
- `GET /api/products/search?term=` - Search products

### Orders
- `GET /api/orders` - List all orders (no auth required)
- `GET /api/orders/{id}` - Get order by ID
- `POST /api/orders` - Create new order
- `PUT /api/orders/{id}/status` - Update order status
- `DELETE /api/orders/{id}` - Delete order
- `GET /api/orders/user/{userId}` - Get orders by user

## Educational Use Only

This project is meant to be:
- Analyzed for vulnerabilities
- Used in training environments
- Enhanced with security fixes as a learning exercise
- Never deployed to any production or internet-facing environment

### Recommended Learning Path

1. Review the code for security issues
2. Identify vulnerabilities based on OWASP Top 10
3. Use AI-assisted tools to suggest fixes
4. Implement secure versions of the endpoints
5. Test the fixed code for functionality and security

## License

Educational use only. Do not redistribute for commercial purposes.

---

**Remember**: Security is a shared responsibility. Always follow secure coding practices in production applications.
