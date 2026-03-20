using Bigbot.Core.DBModels;
using Bigbot.Core.Interface;
using Microsoft.EntityFrameworkCore;

namespace Bigbot.Core.Repositories;

public class UserRepository : GenericRepository<User, int>, IUserRepository
{
    public UserRepository(BigbotContext context) : base(context)
    {
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<User?> GetByIdWithSettingsAsync(int id)
    {
        return await _dbSet.Include(u => u.UserSetting)
                           .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<User?> AuthenticateAsync(string email, string password)
    {
        var user = await GetByEmailAsync(email);
        if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
        {
            return null;
        }
        return user;
    }

    public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
    {
        var user = await GetByIdAsync(userId);
        if (user == null || !BCrypt.Net.BCrypt.Verify(currentPassword, user.PasswordHash))
        {
            return false;
        }

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        user.UpdatedAt = DateTime.UtcNow;

        _dbSet.Update(user);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<User> CreateUserAsync(User user, string password)
    {
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
        user.CreatedAt = DateTime.UtcNow;
        user.UpdatedAt = DateTime.UtcNow;
        user.IsActive = true;

        await _dbSet.AddAsync(user);
        await _context.SaveChangesAsync();
        return user;
    }
}
