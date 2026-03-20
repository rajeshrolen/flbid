using Bigbot.Core.DBModels;

namespace Bigbot.Core.Interface;

public interface IUserSettingRepository : IGenericRepository<UserSetting, int>
{
    Task<UserSetting?> GetByUserIdAsync(int userId);
}
