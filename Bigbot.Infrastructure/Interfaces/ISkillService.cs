using Bigbot.Infrastructure.CustomModal.Models;

namespace Bigbot.Infrastructure.Interfaces;

public interface ISkillService
{
    Task<List<SkillDto>> GetUserSkillsAsync(int userId);
    Task<SkillDto?> GetSkillByIdAsync(int id);
    Task<SkillDto> CreateSkillAsync(CreateSkillDto dto);
    Task<SkillStatsDto> GetSkillStatsAsync(int userId);
    Task<bool> ToggleSkillAsync(int id, bool isEnabled);
    Task<bool> UpdatePriorityAsync(int id, int priority);
    Task<bool> DeleteSkillAsync(int id);
    Task<List<string>> SyncSkillsAsync(int userId);
}
