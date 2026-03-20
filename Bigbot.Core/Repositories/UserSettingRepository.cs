using Bigbot.Core.DBModels;
using Bigbot.Core.Interface;
using Microsoft.EntityFrameworkCore;

namespace Bigbot.Core.Repositories;

public class UserSettingRepository : GenericRepository<UserSetting, int>, IUserSettingRepository
{
    public UserSettingRepository(BigbotContext context) : base(context)
    {
    }

    public async Task<UserSetting?> GetByUserIdAsync(int userId)
    {
        return await _dbSet.FirstOrDefaultAsync(s => s.UserId == userId);
    }
}
