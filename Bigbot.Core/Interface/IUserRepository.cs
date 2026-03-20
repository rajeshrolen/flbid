using Bigbot.Core.DBModels;

namespace Bigbot.Core.Interface;

public interface IUserRepository : IGenericRepository<User, int>
{
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByIdWithSettingsAsync(int id);
    Task<User?> AuthenticateAsync(string email, string password);
    Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
    Task<User> CreateUserAsync(User user, string password);
}
