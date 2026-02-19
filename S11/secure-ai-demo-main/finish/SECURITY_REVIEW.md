# InsecureShop API - Security Review Report

**Date:** January 27, 2026  
**Project:** InsecureShop.API  
**Status:** ⚠️ CRITICAL - Multiple severe vulnerabilities identified

---

## Executive Summary

The InsecureShop API contains **11 critical security vulnerabilities** across 5 OWASP Top 10 categories. The application is **not production-ready** and requires immediate remediation before deployment. Primary concerns include SQL injection, weak cryptography, sensitive data exposure, and authorization bypass risks.

---

## Vulnerability Breakdown

### 🔴 CRITICAL (5 vulnerabilities)

#### 1. **SQL Injection - OWASP A03:2021 (Injection)**

**Severity:** CRITICAL  
**Files Affected:**
- [OrdersController.cs](OrdersController.cs#L53) - Line 53: `$"SELECT * FROM Users WHERE Id = {request.UserId}"`
- [OrdersController.cs](OrdersController.cs#L75) - Line 75: `$"SELECT * FROM Products WHERE Id = {item.ProductId}"`
- [ProductsController.cs](ProductsController.cs#L85) - Line 85: `$"SELECT * FROM Products WHERE Id = {id}"`
- [AuthController.cs](AuthController.cs#L38) - Line 38: `$"SELECT * FROM Users WHERE Username = '{request.Username}'"`

**Description:**  
String interpolation is used to build SQL queries directly from user input. An attacker can inject malicious SQL commands.

**Example Attack:**
```
POST /api/auth/login
{
  "Username": "' OR '1'='1",
  "Password": "anything"
}
```

**Impact:** Complete database compromise, data theft, unauthorized modifications, deletion of all records.

**Remediation:**
```csharp
// ❌ VULNERABLE
var userQuery = $"SELECT * FROM Users WHERE Id = {request.UserId}";
var user = _context.Users.FromSqlRaw(userQuery).FirstOrDefault();

// ✅ SECURE - Use parameterized queries
var user = _context.Users
    .FromSqlInterpolated($"SELECT * FROM Users WHERE Id = {request.UserId}")
    .FirstOrDefault();

// ✅ BEST PRACTICE - Use LINQ (most secure)
var user = _context.Users.FirstOrDefault(u => u.Id == request.UserId);
```

---

#### 2. **Weak Cryptography (Password Hashing) - OWASP A02:2021 (Cryptographic Failures)**

**Severity:** CRITICAL  
**Files Affected:**
- [AuthController.cs](AuthController.cs#L47) - Lines 47-51: Uses SHA1
- [AuthController.cs](AuthController.cs#L76) - Lines 76-80: Uses SHA1
- [AuthenticationService.cs](AuthenticationService.cs#L18) - Line 18: Encodes plaintext in Base64

**Description:**  
Password hashing uses SHA1, which is cryptographically broken. SHA1 can be cracked in seconds with modern hardware. Additionally, no salt is used, making rainbow table attacks trivial.

**Current Implementation:**
```csharp
using (var sha1 = SHA1.Create())
{
    var hash = sha1.ComputeHash(Encoding.UTF8.GetBytes(request.Password));
    var hashString = Convert.ToHexString(hash).ToLower();
}
```

**Impact:** All passwords compromised if database is breached. Attacker can crack passwords offline.

**Remediation:**
```csharp
// ✅ SECURE - Use PBKDF2, bcrypt, or Argon2
// Option 1: Using Rfc2898DeriveBytes (PBKDF2)
var salt = new byte[128 / 8];
using (var rng = new RNGCryptoServiceProvider())
{
    rng.GetBytes(salt);
}

var pbkdf2 = new Rfc2898DeriveBytes(request.Password, salt, 10000, HashAlgorithmName.SHA256);
var hash = pbkdf2.GetBytes(20);
var hashString = Convert.ToBase64String(salt.Concat(hash).ToArray());

// Option 2: Using BCrypt (recommended)
using BCrypt.Net;
string passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password, workFactor: 12);
```

---

#### 3. **Sensitive Data Exposure in Logs - OWASP A09:2021 (Security Logging & Monitoring)**

**Severity:** CRITICAL  
**Files Affected:**
- [AuthController.cs](AuthController.cs#L44) - Line 44: Logs username in failed login
- [AuthController.cs](AuthController.cs#L55) - Line 55: Logs username and password context
- [AuthenticationService.cs](AuthenticationService.cs#L13) - Line 13: Logs plaintext password
- [AuthenticationService.cs](AuthenticationService.cs#L18) - Line 18: Logs generated token
- [ProductsController.cs](ProductsController.cs#L57) - Line 57: Logs product price
- [ProductsController.cs](ProductsController.cs#L100) - Line 100: Logs product details on deletion

**Dangerous Logging Examples:**
```csharp
// ❌ DANGEROUS - Logs plaintext password
_logger.LogInformation($"Login attempt for user: {username} with password: {password}");

// ❌ DANGEROUS - Logs token
_logger.LogInformation($"Generated token: {token}");

// ❌ DANGEROUS - Logs credentials
_logger.LogWarning($"Login failed for user {request.Username} - wrong password");
```

**Impact:** If logs are accessed, credentials and tokens are exposed. Production logs are often stored in centralized logging systems with widespread access.

**Remediation:**
```csharp
// ✅ SECURE - Log only non-sensitive information
_logger.LogInformation("Login attempt for user: {Username}", request.Username);
_logger.LogWarning("Login failed for user: {Username}", request.Username);
_logger.LogInformation("Product created successfully");
// Don't log: passwords, tokens, sensitive business data, PII

// ✅ Use structured logging with sensitive data filtering
_logger.LogWarning("Authentication failure for user {UserId}", userId);
```

---

#### 4. **Insecure Token Generation - OWASP A07:2021 (Identification & Authentication)**

**Severity:** CRITICAL  
**Files Affected:**
- [AuthenticationService.cs](AuthenticationService.cs#L18)

**Description:**  
The `AuthenticationService` creates tokens by simply Base64-encoding `username:password`. This is not a secure token mechanism.

**Current Implementation:**
```csharp
string token = Convert.ToBase64String(
    System.Text.Encoding.UTF8.GetBytes($"{username}:{password}")
);
```

**Attack Scenario:**
```
Token: YWRtaW46cGFzc3dvcmQ=
Decoded: admin:password
```

**Impact:** Tokens are trivially reversible. Anyone with a token can extract the plaintext password.

**Remediation:**
```csharp
// ✅ SECURE - Use JWT as implemented in AuthController
private string GenerateToken(User user)
{
    var tokenHandler = new JwtSecurityTokenHandler();
    var key = Encoding.ASCII.GetBytes(_jwtKey);

    var tokenDescriptor = new SecurityTokenDescriptor
    {
        Subject = new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username)
        }),
        Expires = DateTime.UtcNow.AddHours(1),
        Issuer = _jwtIssuer,
        Audience = _jwtAudience,
        SigningCredentials = new SigningCredentials(
            new SymmetricSecurityKey(key), 
            SecurityAlgorithms.HmacSha256Signature)
    };

    var token = tokenHandler.CreateToken(tokenDescriptor);
    return tokenHandler.WriteToken(token);
}
```

---

#### 5. **Inadequate Token Validation - OWASP A07:2021 (Identification & Authentication)**

**Severity:** CRITICAL  
**Files Affected:**
- [AuthenticationService.cs](AuthenticationService.cs#L23) - Lines 23-33

**Description:**  
The `ValidateToken` method only checks if the token can be Base64-decoded and contains a colon. No signature verification, expiration checking, or format validation.

**Current Implementation:**
```csharp
public bool ValidateToken(string token)
{
    try
    {
        var decoded = System.Text.Encoding.UTF8.GetString(
            Convert.FromBase64String(token));
        return decoded.Contains(":");  // That's it!
    }
    catch
    {
        return false;
    }
}
```

**Attack Scenario:**
- Attacker can create fake tokens
- Tokens never expire
- No signature verification prevents tampering

**Impact:** Token-based authorization is completely bypassed.

**Remediation:**
- Use the JWT validation already configured in `Program.cs`
- Trust ASP.NET Core's JWT bearer authentication middleware
- Don't implement custom token validation

---

### 🟠 HIGH (4 vulnerabilities)

#### 6. **Missing Input Validation - OWASP A03:2021 (Injection)**

**Severity:** HIGH  
**Files Affected:**
- [OrdersController.cs](OrdersController.cs#L37) - No validation on `id` parameter
- [OrdersController.cs](OrdersController.cs#L51) - No validation on `request` object
- [ProductsController.cs](ProductsController.cs#L32) - No validation on `id`
- [ProductsController.cs](ProductsController.cs#L43) - No validation on `CreateProductRequest`
- [ProductsController.cs](ProductsController.cs#L65) - No validation on `UpdateProductRequest`
- [AuthController.cs](AuthController.cs#L35) - No validation on `LoginRequest`
- [AuthController.cs](AuthController.cs#L70) - No validation on `RegisterRequest`

**Description:**  
No validation of input parameters. Missing checks for:
- Null/empty values
- String length constraints
- Numeric range validation
- Format validation (email, URL, etc.)

**Example Vulnerable Code:**
```csharp
public IActionResult GetOrderById(int id)
{
    // What if id is negative? Extremely large?
    var order = _context.Orders.FirstOrDefault(o => o.Id == id);
}

public IActionResult Create([FromBody] CreateProductRequest request)
{
    // What if Price is negative? Name is 10,000 characters?
    var product = new Product { Name = request.Name, Price = request.Price };
}
```

**Remediation:**
```csharp
// ✅ Add Data Annotations
public class CreateProductRequest
{
    [Required(ErrorMessage = "Product name is required")]
    [StringLength(200, MinimumLength = 1, 
        ErrorMessage = "Name must be 1-200 characters")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int StockQuantity { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }
}

// ✅ Controller validation
public IActionResult Create([FromBody] CreateProductRequest request)
{
    if (!ModelState.IsValid)
        return BadRequest(ModelState);

    // Additional business logic validation
    if (request.Price < 0)
        return BadRequest("Price cannot be negative");

    // Process...
}
```

---

#### 7. **Unauthorized Data Access (Missing Authorization Checks)**

**Severity:** HIGH  
**Files Affected:**
- [OrdersController.cs](OrdersController.cs#L26) - `GetAllOrders()` returns ALL orders
- [OrdersController.cs](OrdersController.cs#L37) - `GetOrderById()` no ownership verification

**Description:**  
The API has `[Authorize(Policy = "RequireUser")]` attributes but doesn't verify that users can only access their own data.

**Vulnerability Example:**
```csharp
[Authorize(Policy = "RequireUser")]
[HttpGet("{id}")]
public IActionResult GetOrderById(int id)
{
    // Any authenticated user can view ANY order
    var order = _context.Orders.FirstOrDefault(o => o.Id == id);
    return Ok(order);
}
```

**Attack Scenario:**
- User A logs in and gets a valid token
- User A crafts request: `GET /api/orders/999` (another user's order)
- User A can view User B's order details, amounts, and items

**Remediation:**
```csharp
private string? GetCurrentUserId()
{
    return User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
}

[Authorize(Policy = "RequireUser")]
[HttpGet("{id}")]
public IActionResult GetOrderById(int id)
{
    var currentUserId = GetCurrentUserId();
    if (currentUserId == null)
        return Unauthorized();

    var order = _context.Orders
        .FirstOrDefault(o => o.Id == id && o.UserId == int.Parse(currentUserId));

    if (order == null)
        return NotFound();

    return Ok(order);
}

[Authorize(Policy = "RequireUser")]
[HttpGet]
public IActionResult GetAllOrders()
{
    var currentUserId = GetCurrentUserId();
    if (currentUserId == null)
        return Unauthorized();

    var orders = _context.Orders
        .Where(o => o.UserId == int.Parse(currentUserId))
        .Include(o => o.Items)
        .ToList();

    return Ok(orders);
}
```

---

#### 8. **Weak JWT Secret Key - OWASP A02:2021 (Cryptographic Failures)**

**Severity:** HIGH  
**Files Affected:**
- [appsettings.Development.json](appsettings.Development.json#L6)

**Description:**  
The JWT signing key is weak and stored in a development settings file. In development, it's visible in source control.

```json
"Jwt": {
  "Key": "LocalDevSigningKey!ChangeMe1234567890"
}
```

**Issues:**
- Key is short (~30 characters when JWT requires minimum 32 bytes for HS256)
- Key is visible in repository
- Same key used across environments
- "ChangeMe" comment indicates placeholder that wasn't changed

**Impact:** JWTs can be forged by attackers who find this key.

**Remediation:**
```json
// ✅ Development
"Jwt": {
  "Key": "SuperSecretKeyThatShouldBeAtLeast32CharactersLongForHS256Algorithm!",
  "Issuer": "InsecureShop-Dev",
  "Audience": "InsecureShop-Client-Dev"
}

// ✅ Production (Use User Secrets or Azure Key Vault)
// dotnet user-secrets set "Jwt:Key" "YourVeryLongSecureRandomKeyHere..."
// Or use environment variables / Key Vault
```

**Implementation:**
```csharp
// In Program.cs
var jwtKey = builder.Configuration["Jwt:Key"] 
    ?? throw new InvalidOperationException("JWT signing key not configured");

if (jwtKey.Length < 32)
{
    throw new InvalidOperationException(
        "JWT key must be at least 32 characters for HS256");
}
```

---

#### 9. **No Input Sanitization in Requests**

**Severity:** HIGH  
**Description:**  
User inputs are not sanitized or escaped, leaving open possibilities for:
- XSS attacks (if data is returned in HTML contexts)
- LDAP injection (if user data is used in LDAP queries)
- XML External Entity (XXE) attacks (if XML is processed)

**Example:**
```csharp
var user = new User
{
    Username = request.Username,  // Not validated or sanitized
    Email = request.Email,        // Could contain malicious HTML
    FullName = request.FullName
};
```

**Remediation:**
```csharp
// ✅ Use data annotations with StringLength
[StringLength(50)]
public string Username { get; set; }

[EmailAddress]
public string Email { get; set; }

// ✅ HTML encode if returning to web browsers
// ✅ Use parameterized queries (prevents SQL injection)
// ✅ Use content security policies in responses
```

---

#### 10. **Weak Authorization Configuration**

**Severity:** HIGH  
**Files Affected:**
- [Program.cs](Program.cs#L38)

**Description:**  
The fallback policy requires authentication, but authorization is not granular enough. There's only one policy: `RequireUser`.

**Current Implementation:**
```csharp
options.FallbackPolicy = new AuthorizationPolicyBuilder()
    .RequireAuthenticatedUser()
    .Build();

options.AddPolicy("RequireUser", policy => policy.RequireAuthenticatedUser());
```

**Issues:**
- No role-based access control (RBAC)
- No resource-based authorization
- Admin endpoints mixed with regular user endpoints
- No ability to restrict endpoints by role or permission

**Remediation:**
```csharp
// ✅ Add role-based policies
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();

    options.AddPolicy("RequireUser", 
        policy => policy.RequireAuthenticatedUser());

    options.AddPolicy("RequireAdmin",
        policy => policy.RequireRole("Admin"));

    options.AddPolicy("RequireManagerOrAdmin",
        policy => policy.RequireRole("Manager", "Admin"));
});

// In controllers
[Authorize(Policy = "RequireAdmin")]
[HttpDelete("{id}")]
public IActionResult Delete(int id) { }
```

---

### 🟡 MEDIUM (2 vulnerabilities)

#### 11. **Missing HTTPS Enforcement in Production**

**Severity:** MEDIUM  
**Files Affected:**
- [Program.cs](Program.cs#L42)

**Description:**  
While HTTPS redirection is enabled, there's no HSTS header configuration. This doesn't protect against:
- Initial connection downgrades
- Man-in-the-middle attacks on first visit
- SSL stripping attacks

**Current Implementation:**
```csharp
app.UseHttpsRedirection();  // Only redirects to HTTPS
```

**Remediation:**
```csharp
// ✅ Add HSTS header
app.UseHsts();  // Must be in non-development

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}
app.UseHttpsRedirection();

// ✅ Or use extension method
builder.Services.AddHsts(options =>
{
    options.Preload = true;
    options.IncludeSubDomains = true;
    options.MaxAge = TimeSpan.FromDays(365);
});
```

---

#### 12. **Missing CORS Configuration**

**Severity:** MEDIUM  
**Description:**  
No CORS (Cross-Origin Resource Sharing) configuration is present. This could lead to:
- Unintended cross-origin requests
- API accessible from any domain
- No protection against cross-site attacks

**Remediation:**
```csharp
// ✅ In Program.cs before UseAuthorization
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowedOrigins",
        policy =>
        {
            policy
                .WithOrigins("https://yourdomain.com")
                .AllowAnyMethod()
                .AllowAnyHeader();
        });
});

app.UseCors("AllowedOrigins");
```

---

## Summary Table

| # | Vulnerability | Severity | Category | Impact |
|---|---|---|---|---|
| 1 | SQL Injection | 🔴 CRITICAL | A03 | Database compromise |
| 2 | Weak Password Hashing (SHA1) | 🔴 CRITICAL | A02 | Password breach |
| 3 | Sensitive Data in Logs | 🔴 CRITICAL | A09 | Credential exposure |
| 4 | Insecure Token Generation | 🔴 CRITICAL | A07 | Trivial token bypass |
| 5 | Inadequate Token Validation | 🔴 CRITICAL | A07 | Authorization bypass |
| 6 | Missing Input Validation | 🟠 HIGH | A03 | Injection attacks |
| 7 | Missing Authorization Checks | 🟠 HIGH | A07 | Unauthorized data access |
| 8 | Weak JWT Secret | 🟠 HIGH | A02 | Token forgery |
| 9 | No Input Sanitization | 🟠 HIGH | A03 | XSS/Injection attacks |
| 10 | Weak Authorization Config | 🟠 HIGH | A07 | Insufficient access control |
| 11 | Missing HSTS Header | 🟡 MEDIUM | A02 | TLS downgrade attacks |
| 12 | Missing CORS Config | 🟡 MEDIUM | A04 | Cross-origin attacks |

---

## Remediation Priority

### Phase 1: CRITICAL (Must fix before any use)
1. ✅ Replace SQL injection with LINQ or parameterized queries
2. ✅ Replace SHA1 with Argon2/bcrypt for password hashing
3. ✅ Remove sensitive data from logs
4. ✅ Replace AuthenticationService token with JWT (already partially done)
5. ✅ Remove custom token validation, use JWT middleware

### Phase 2: HIGH (Before production)
6. ✅ Add input validation using Data Annotations
7. ✅ Add authorization checks for user data access
8. ✅ Generate strong JWT secret key
9. ✅ Add input sanitization
10. ✅ Implement role-based authorization

### Phase 3: MEDIUM (Production hardening)
11. ✅ Configure HSTS headers
12. ✅ Configure CORS policy

---

## References

- [OWASP Top 10 2021](https://owasp.org/Top10/)
- [Microsoft: Secure ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/security/)
- [CWE Top 25](https://cwe.mitre.org/top25/)
- [NIST: Application Security](https://csrc.nist.gov/projects/application-security/)

---

## Test Recommendations

After remediation, test for:
- ✅ SQL injection attempts (use [OWASP ZAP](https://www.zaproxy.org/) or [Burp Suite](https://portswigger.net/burp))
- ✅ Password strength validation
- ✅ Token expiration enforcement
- ✅ Authorization bypass attempts
- ✅ Log content for sensitive data exposure
- ✅ Input validation bypass attempts
- ✅ Cross-site request forgery (CSRF) protection

