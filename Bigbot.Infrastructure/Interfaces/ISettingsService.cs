using Bigbot.Infrastructure.CustomModal.Models;

namespace Bigbot.Infrastructure.Interfaces;

public interface ISettingsService
{
    Task<SettingsDto?> GetSettingsAsync(int userId);
    Task<bool> UpdateSettingsAsync(int userId, UpdateSettingsDto dto);
}
