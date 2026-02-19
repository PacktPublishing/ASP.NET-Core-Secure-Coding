namespace InsecureShop.API.Services;

public class AuthenticationService : IAuthenticationService
{
    private readonly ILogger<AuthenticationService> _logger;

    public AuthenticationService(ILogger<AuthenticationService> logger)
    {
        _logger = logger;
    }

    // VULNERABILITY: Custom authentication logic – OWASP A07
    // VULNERABILITY: Weak cryptography – OWASP A02
    public string? Authenticate(string username, string password)
    {
        // VULNERABILITY: No input validation – OWASP A03
        // VULNERABILITY: Sensitive data logged – OWASP A09
        _logger.LogInformation($"Login attempt for user: {username} with password: {password}");

        // Simulate token generation (not a real JWT or secure token)
        string token = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes($"{username}:{password}"));
        
        // VULNERABILITY: Sensitive data logged – OWASP A09
        _logger.LogInformation($"Generated token: {token}");

        return token;
    }

    // VULNERABILITY: Naive token validation – OWASP A07
    public bool ValidateToken(string token)
    {
        try
        {
            // Simply check if token can be decoded - no signature verification
            var decoded = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(token));
            return decoded.Contains(":");
        }
        catch
        {
            return false;
        }
    }
}
