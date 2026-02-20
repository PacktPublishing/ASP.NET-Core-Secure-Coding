# Security Audit Report - PulseClinic API

## Executive Summary
A comprehensive security audit was performed on the PulseClinic API application. Multiple critical and high-severity vulnerabilities were identified and remediated.

## Vulnerabilities Fixed

### 1. SQL Injection (CRITICAL)
**Location:** `AppointmentsController.SearchAppointments` (Line 85)

**Issue:** The search endpoint used `FromSqlRaw` with string concatenation, allowing attackers to inject arbitrary SQL:
```csharp
var sql = $"SELECT * FROM AppointmentRequests WHERE Reason LIKE '%{q}%'...";
var results = await _context.AppointmentRequests.FromSqlRaw(sql).ToListAsync();
```

**Attack Example:**
```
?q=' OR 1=1 UNION SELECT * FROM StaffNotes --
```

**Fix:** Replaced with parameterized LINQ queries using `EF.Functions.Like`:
```csharp
query = query.Where(a =>
    EF.Functions.Like(a.Reason, $"%{term}%") ||
    EF.Functions.Like(a.Notes, $"%{term}%") ||
    EF.Functions.Like(a.Status, $"%{term}%"));
```

---

### 2. Second-Order SQL Injection (CRITICAL)
**Location:** `IntakesController.SearchIntakesSqlSafe` (Lines 105, 114)

**Issue:** The ORDER BY clause used string interpolation with user input in raw SQL:
```csharp
results = await _context.PatientIntakes
    .FromSqlRaw($"SELECT * FROM PatientIntakes ORDER BY {orderByColumn}")
    .ToListAsync();
```

**Attack Example:**
```
?sort=FullName; DROP TABLE PatientIntakes--
```

**Fix:** Replaced with LINQ expression trees:
```csharp
query = sort?.Trim().ToLowerInvariant() switch
{
    "email" => query.OrderBy(x => x.Email),
    "createdon" => query.OrderByDescending(x => x.CreatedOn),
    _ => query.OrderBy(x => x.FullName)
};
```

---

### 3. Regular Expression Denial of Service (ReDoS) (HIGH)
**Location:** `IntakeDtos.IsPhoneValid()` (Line 61)

**Issue:** Vulnerable regex pattern with catastrophic backtracking:
```csharp
var pattern = @"^(\+\d{1,3})?[\s-]?(\(?\d{3}\)?[\s-]?)*\d{3}[\s-]?\d{4}$";
return Regex.IsMatch(Phone, pattern);
```

**Attack Example:**
```
Phone: "+1-555-((((((((((((((((((((((((((((((((("
```

**Fix:** 
1. Removed the vulnerable `IsPhoneValid()` method entirely
2. Removed the call to it in `IntakesController.CreateIntake`
3. Validation now uses `SafePhoneAttribute` with regex timeout:
```csharp
[GeneratedRegex(@"^\+?[\d\s\-\(\)]{10,20}$", RegexOptions.None, matchTimeoutMilliseconds: 100)]
```

---

### 4. Path Traversal (HIGH)
**Location:** `FilesController.DownloadFile` (Line 183)

**Issue:** Insufficient path validation could allow directory traversal

**Fix:** Added comprehensive path validation:
```csharp
var fullPath = Path.GetFullPath(filePath);
if (!fullPath.StartsWith(Path.GetFullPath(_uploadRoot)))
{
    _logger.LogError("Security violation: Attempted path traversal for file {FileId}", id);
    return BadRequest("Invalid file path");
}
```

Also added filename validation in upload:
```csharp
public bool IsValidFileName()
{
    if (File?.FileName.Contains("..") || 
        File.FileName.Contains('/') || 
        File.FileName.Contains('\\'))
        return false;
    return true;
}
```

---

### 5. Content Type Validation (MEDIUM)
**Location:** `FilesController.DownloadFile`

**Issue:** No validation on content types served to users

**Fix:** Added content type allowlist:
```csharp
private static bool IsAllowedContentType(string contentType)
{
    var allowed = new[]
    {
        "image/png", "image/jpeg", "image/jpg",
        "text/plain", "application/pdf", "application/octet-stream"
    };
    return allowed.Contains(contentType, StringComparer.OrdinalIgnoreCase);
}
```

---

### 6. Information Disclosure (MEDIUM)
**Locations:** Multiple controllers

**Issues:**
- Exception details exposed in responses
- Sensitive data in logs
- Health check revealing system details

**Fixes:**
1. Removed detailed exception information from error responses
2. Sanitized logging to avoid exposing filenames and user input
3. Generic error messages for health checks

---

### 7. Missing Security Headers (MEDIUM)
**Location:** `Program.cs`

**Issue:** No security headers configured

**Fix:** Added comprehensive security headers middleware:
```csharp
app.Use(async (context, next) =>
{
    context.Response.Headers.Append("X-Content-Type-Options", "nosniff");
    context.Response.Headers.Append("X-Frame-Options", "DENY");
    context.Response.Headers.Append("X-XSS-Protection", "1; mode=block");
    context.Response.Headers.Append("Referrer-Policy", "strict-origin-when-cross-origin");
    context.Response.Headers.Append("Content-Security-Policy", 
        "default-src 'self'; script-src 'self'; style-src 'self' 'unsafe-inline'; img-src 'self' data:; font-src 'self'; connect-src 'self'; frame-ancestors 'none'");
    context.Response.Headers.Append("Permissions-Policy", "geolocation=(), microphone=(), camera=()");
    await next();
});
```

---

### 8. Missing CORS Configuration (MEDIUM)
**Location:** `Program.cs`

**Issue:** No CORS policy configured

**Fix:** Added restrictive CORS policy:
```csharp
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:3000", "https://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});
```

---

### 9. Host Header Injection (LOW)
**Location:** `appsettings.json`

**Issue:** `AllowedHosts` set to `"*"` allowing any host

**Fix:** Restricted to localhost:
```json
"AllowedHosts": "localhost;127.0.0.1"
```

---

### 10. Database Constraints (LOW)
**Location:** `PulseClinicDbContext.cs`

**Issue:** No maximum length constraints on database columns

**Fix:** Added `HasMaxLength` constraints matching DTO validation:
```csharp
entity.Property(e => e.FullName).IsRequired().HasMaxLength(200);
entity.Property(e => e.Email).IsRequired().HasMaxLength(320);
entity.Property(e => e.Phone).IsRequired().HasMaxLength(20);
// ... etc
```

---

## Security Features Already Present

1. ? **File Upload Validation**
   - File signature verification
   - Extension allowlist/denylist
   - Size limits (10MB)
   - Antivirus scanning with ClamAV
   - Quarantine workflow

2. ? **Input Validation**
   - DataAnnotations validation attributes
   - Custom validation attributes (PastDateOnly, FutureDateOnly, SafePhone, MaxFileSize)
   - Email format validation
   - Date range validation

3. ? **XSS Protection**
   - HTML encoding on staff notes (HtmlEncoder.Default.Encode)
   - Already stored encoded in database

4. ? **Cryptographic Hash Verification**
   - SHA256 hashing of uploaded files

---

## Recommendations for Production

1. **Authentication & Authorization**
   - Implement JWT or cookie-based authentication
   - Add role-based authorization (RBAC)
   - Protect all endpoints with [Authorize] attribute

2. **Rate Limiting**
   - Implement rate limiting on file upload endpoints
   - Add rate limiting on search endpoints
   - Consider using AspNetCoreRateLimit library

3. **Logging & Monitoring**
   - Implement structured logging (Serilog)
   - Add security event monitoring
   - Set up alerting for suspicious activities

4. **HTTPS Enforcement**
   - Force HTTPS in production
   - Implement HSTS headers
   - Use proper TLS certificates

5. **Database Security**
   - Use parameterized queries (already done)
   - Implement connection string encryption
   - Enable SQL audit logging
   - Regular security updates

6. **File Storage**
   - Consider cloud storage (Azure Blob, AWS S3)
   - Implement file retention policies
   - Add file access audit logging

7. **Additional Headers**
   - Expect-CT header
   - NEL (Network Error Logging)
   - Report-To directive

8. **Input Validation Enhancements**
   - Add request size limits globally
   - Implement anti-automation (CAPTCHA)
   - Add IP-based blocking for repeat offenders

9. **Secrets Management**
   - Move to Azure Key Vault or similar
   - Never commit secrets to source control
   - Rotate credentials regularly

10. **Security Testing**
    - Regular penetration testing
    - Automated security scanning (SAST/DAST)
    - Dependency vulnerability scanning

---

## Testing Recommendations

1. Test SQL injection payloads against all search endpoints
2. Test ReDoS patterns against phone validation
3. Test path traversal attempts in file operations
4. Verify all security headers are present
5. Test CORS policy enforcement
6. Verify error messages don't leak sensitive information
7. Test file upload with various malicious files
8. Verify antivirus integration works correctly

---

## Conclusion

All critical and high-severity vulnerabilities have been remediated. The application now follows security best practices for:
- Input validation
- SQL injection prevention
- ReDoS protection
- Path traversal prevention
- Information disclosure prevention
- Security header implementation

The application is significantly more secure but should not be deployed to production without implementing the recommended authentication, authorization, and additional security controls.

---

**Audit Date:** 2024
**Auditor:** GitHub Copilot AI Security Audit
**Status:** ? PASSED (with production recommendations)
