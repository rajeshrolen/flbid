using Bigbot.Infrastructure.CustomModal.Models;
using Bigbot.Core.Interface;
using Bigbot.Core.DBModels;


namespace Bigbot.Infrastructure.Interfaces;

public interface IUserService
{
    Task<UserModal?> GetUserByIdAsync(int userId);
    Task<UserModal?> GetUserByEmailAsync(string email);
    Task<(UserModal? User, string? PasswordHash)> GetUserByEmailWithPasswordAsync(string email);
    Task<UserModal> CreateUserAsync(User user, string password, string? firstName = null, string? lastName = null);
    Task<UserSettings?> GetUserSettingsAsync(int userId);
    Task UpdateUserAsync(UserModal user);
}
