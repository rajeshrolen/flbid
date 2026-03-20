using Bigbot.Infrastructure.CustomModal.Models;

namespace Bigbot.Infrastructure.Interfaces;

public interface IAuthService
{
    Task<AuthResponse?> LoginAsync(LoginDto loginDto);
    Task<AuthResponse?> RegisterAsync(RegisterDto registerDto);
}
