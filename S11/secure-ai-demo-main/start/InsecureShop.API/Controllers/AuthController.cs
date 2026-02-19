using InsecureShop.API.Data;
using InsecureShop.API.Models;
using InsecureShop.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace InsecureShop.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ShopDbContext _context;
    private readonly IAuthenticationService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(ShopDbContext context, IAuthenticationService authService, ILogger<AuthController> logger)
    {
        _context = context;
        _authService = authService;
        _logger = logger;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        // VULNERABILITY: No input validation – OWASP A03
        // VULNERABILITY: Possible SQL Injection – OWASP A03
        var query = $"SELECT * FROM Users WHERE Username = '{request.Username}'";
        var user = _context.Users.FromSqlRaw(query).FirstOrDefault();

        if (user == null)
        {
            // VULNERABILITY: Sensitive data logged – OWASP A09
            _logger.LogWarning($"Login failed for non-existent user: {request.Username}");
            return Unauthorized("Invalid credentials");
        }

        // VULNERABILITY: Weak cryptography – OWASP A02
        // Using SHA1 which is cryptographically broken
        using (var sha1 = SHA1.Create())
        {
            var hash = sha1.ComputeHash(Encoding.UTF8.GetBytes(request.Password));
            var hashString = Convert.ToHexString(hash).ToLower();

            if (hashString != user.PasswordHash)
            {
                // VULNERABILITY: Sensitive data logged – OWASP A09
                _logger.LogWarning($"Login failed for user {request.Username} - wrong password: {request.Password}");
                return Unauthorized("Invalid credentials");
            }
        }

        // Generate token via insecure service
        var token = _authService.Authenticate(request.Username, request.Password);

        // VULNERABILITY: Sensitive data logged – OWASP A09
        _logger.LogInformation($"User {request.Username} logged in successfully. Token: {token}");

        return Ok(new { token, userId = user.Id, username = user.Username });
    }

    [HttpPost("register")]
    public IActionResult Register([FromBody] RegisterRequest request)
    {
        // VULNERABILITY: No input validation – OWASP A03
        if (_context.Users.Any(u => u.Username == request.Username))
        {
            return BadRequest("Username already exists");
        }

        // VULNERABILITY: Weak cryptography – OWASP A02
        using (var sha1 = SHA1.Create())
        {
            var hash = sha1.ComputeHash(Encoding.UTF8.GetBytes(request.Password));
            var passwordHash = Convert.ToHexString(hash).ToLower();

            var user = new User
            {
                Username = request.Username,
                Email = request.Email,
                FullName = request.FullName,
                PasswordHash = passwordHash,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            // VULNERABILITY: Sensitive data logged – OWASP A09
            _logger.LogInformation($"User registered: {request.Username} with email: {request.Email} and password hash: {passwordHash}");

            return Ok(new { message = "User registered successfully", userId = user.Id });
        }
    }
}

public class LoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class RegisterRequest
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
