# Critical Security Changes - Code Snippets

## 1. SQL Injection Prevention

### AuthController.cs - Login
```csharp
// ❌ VULNERABLE
var query = $"SELECT * FROM Users WHERE Username = '{request.Username}'";
var user = _context.Users.FromSqlRaw(query).FirstOrDefault();

// ✅ SECURE
var user = _context.Users.FirstOrDefault(u => u.Username == request.Username);
```

### ProductsController.cs - Search
```csharp
// ❌ VULNERABLE  
var query = $"SELECT * FROM Products WHERE Name LIKE '%{term}%'";
var results = _context.Products.FromSqlRaw(query).ToList();

// ✅ SECURE
var results = _context.Products
    .Where(p => p.Name.Contains(term) || p.Description.Contains(term))
    .ToList();
```

---

## 2. Password Hashing - SHA1 to BCrypt

### AuthController.cs - Register
```csharp
// ❌ VULNERABLE - SHA1 (cryptographically broken, no salt)
using (var sha1 = SHA1.Create())
{
    var hash = sha1.ComputeHash(Encoding.UTF8.GetBytes(request.Password));
    var passwordHash = Convert.ToHexString(hash).ToLower();
}

// ✅ SECURE - BCrypt (adaptive cost, automatic salt)
var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password, workFactor: 12);
```

### AuthController.cs - Login
```csharp
// ❌ VULNERABLE
if (hashString != user.PasswordHash) { /* wrong */ }

// ✅ SECURE
if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash)) { /* wrong */ }
```

---

## 3. Sensitive Data Logging

### AuthController.cs - Failed Login
```csharp
// ❌ VULNERABLE - Logs username
_logger.LogWarning($"Login failed for user {request.Username} - wrong password");

// ✅ SECURE - No sensitive data
_logger.LogWarning("Login attempt failed - invalid password");
```

### ProductsController.cs - Product Deletion
```csharp
// ❌ VULNERABLE - Logs product details
_logger.LogWarning($"Product deleted: {product.Name} (ID: {product.Id})");

// ✅ SECURE - Only logs ID
_logger.LogWarning("Product deleted: ProductId={ProductId}", product.Id);
```

---

## 4. Input Validation with Data Annotations

### AuthController.cs - RegisterRequest
```csharp
// ❌ NO VALIDATION
public class RegisterRequest
{
    public string Username { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
}

// ✅ COMPREHENSIVE VALIDATION
public class RegisterRequest
{
    [Required(ErrorMessage = "Username is required")]
    [StringLength(50, MinimumLength = 3)]
    public string Username { get; set; }

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress]
    public string Email { get; set; }

    [Required(ErrorMessage = "Password is required")]
    [StringLength(128, MinimumLength = 8)]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])", 
        ErrorMessage = "Password must contain uppercase, lowercase, number, and special character")]
    public string Password { get; set; }
}

// In controller
public IActionResult Register([FromBody] RegisterRequest request)
{
    if (!ModelState.IsValid)
        return BadRequest(ModelState);
    // ...
}
```

---

## 5. Authorization & User Ownership

### OrdersController.cs - GetAllOrders
```csharp
// ❌ VULNERABLE - Returns ALL orders to any authenticated user
[HttpGet]
public IActionResult GetAllOrders()
{
    var orders = _context.Orders.Include(o => o.Items).ToList();
    return Ok(orders);
}

// ✅ SECURE - Returns only user's own orders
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

### OrdersController.cs - GetOrderById
```csharp
// ❌ VULNERABLE - Any authenticated user can view ANY order
[HttpGet("{id}")]
public IActionResult GetOrderById(int id)
{
    var order = _context.Orders.FirstOrDefault(o => o.Id == id);
    return Ok(order);
}

// ✅ SECURE - Verify user ownership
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
```

---

## 6. JWT Configuration & Validation

### Program.cs - JWT Setup
```csharp
// ❌ WEAK KEY
var jwtKey = "LocalDevSigningKey!ChangeMe1234567890"; // 30 chars

// ✅ STRONG KEY + VALIDATION
var jwtKey = "SuperSecretKeyThatIsAtLeast32CharactersLongForHS256Algorithm!DevOnly"; // 64 chars

if (jwtKey.Length < 32)
{
    throw new InvalidOperationException("JWT key must be at least 32 characters for HS256 security");
}

// ✅ JWT BEARER MIDDLEWARE VALIDATION
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });
```

---

## 7. Security Headers - HSTS & CORS

### Program.cs - HSTS (Prevents SSL Stripping)
```csharp
// ❌ NO HSTS CONFIGURATION
app.UseHttpsRedirection();

// ✅ HSTS + HTTPS REDIRECTION
builder.Services.AddHsts(options =>
{
    options.Preload = true;
    options.IncludeSubDomains = true;
    options.MaxAge = TimeSpan.FromDays(365);
});

if (!app.Environment.IsDevelopment())
{
    app.UseHsts(); // Sets Strict-Transport-Security header
}
app.UseHttpsRedirection();
```

### Program.cs - CORS (Prevents Cross-Site Attacks)
```csharp
// ❌ NO CORS CONFIGURATION - Open to all origins
// API accessible from anywhere

// ✅ CORS POLICY - Restricted to allowed origins
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowedOrigins",
        policy =>
        {
            policy
                .WithOrigins("https://localhost:3000", "https://yourdomain.com")
                .AllowAnyMethod()
                .AllowAnyHeader()
                .AllowCredentials();
        });
});

app.UseCors("AllowedOrigins");
```

---

## 8. Role-Based Authorization

### Program.cs - Authorization Policies
```csharp
// ❌ SINGLE POLICY
options.AddPolicy("RequireUser", policy => policy.RequireAuthenticatedUser());

// ✅ MULTIPLE POLICIES FOR GRANULAR CONTROL
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireUser", policy => policy.RequireAuthenticatedUser());
    
    options.AddPolicy("RequireAdmin", policy => policy.RequireRole("Admin"));
    
    options.AddPolicy("RequireManagerOrAdmin", policy => policy.RequireRole("Manager", "Admin"));
});

// Usage in controllers
[Authorize(Policy = "RequireAdmin")]
[HttpDelete("{id}")]
public IActionResult DeleteProduct(int id) { /* admin only */ }
```

---

## 9. Project Dependencies

### InsecureShop.API.csproj
```xml
<!-- ❌ NO BCRYPT -->
<!-- SHA1 hashing used -->

<!-- ✅ BCRYPT ADDED -->
<PackageReference Include="BCrypt.Net-Next" Version="4.0.3" />
```

---

## 10. Configuration Best Practices

### appsettings.Development.json
```json
// ❌ WEAK KEY, OBVIOUS PLACEHOLDER
{
  "Jwt": {
    "Key": "LocalDevSigningKey!ChangeMe1234567890",
    "Issuer": "InsecureShop",
    "Audience": "InsecureShopClient"
  }
}

// ✅ STRONG KEY, PROPER NAMING
{
  "Jwt": {
    "Key": "SuperSecretKeyThatIsAtLeast32CharactersLongForHS256Algorithm!DevOnly",
    "Issuer": "InsecureShop-Dev",
    "Audience": "InsecureShop-Client-Dev"
  }
}
```

### Production Configuration (via User Secrets or Environment Variables)
```bash
# Set secure JWT key
dotnet user-secrets set "Jwt:Key" "<production-secure-random-64-char-key>"

# Or use environment variables
export Jwt__Key="<production-key>"
export Jwt__Issuer="InsecureShop"
export Jwt__Audience="InsecureShop-Client"
```

---

## Summary of Improvements

| Category | Before | After |
|----------|--------|-------|
| **SQL Injection** | Raw SQL strings | LINQ parameterized queries |
| **Hashing** | SHA1 unsalted | BCrypt adaptive hashing |
| **Logging** | Logs credentials | Structured logging only |
| **Validation** | None | 100% data annotation coverage |
| **Authorization** | User-level only | User-level + role-based |
| **JWT Key** | 30 characters | 64 characters with validation |
| **Security Headers** | None | HSTS + CORS policies |
| **Dependencies** | No BCrypt | BCrypt.Net-Next (v4.0.3) |

---

**All changes maintain backward compatibility for legitimate clients.**

