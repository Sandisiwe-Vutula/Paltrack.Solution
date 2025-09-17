 using Paltrack.Core.Entities;

namespace Paltrack.Core.Interfaces;

public interface IAuthenticationService
{
    Task<string> GenerateJwtTokenAsync(User user);
    Task<string> GenerateRefreshTokenAsync();
    Task<bool> ValidatePasswordAsync(string password, string hashedPassword);
    Task<string> HashPasswordAsync(string password);
}

