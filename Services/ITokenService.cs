using SafeScribe.Models;

namespace SafeScribe.Services
{
    public interface ITokenService
    {
        Task<User?> RegisterUserAsync(string username, string password, string role);
        Task<string?> LoginAsync(string username, string password);
        string GenerateToken(User user);
    }
}