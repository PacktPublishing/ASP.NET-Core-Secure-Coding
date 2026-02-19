namespace InsecureShop.API.Services;

public interface IAuthenticationService
{
    string? Authenticate(string username, string password);
    bool ValidateToken(string token);
}
