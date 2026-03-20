using Bigbot.Core.DBModels;

namespace Bigbot.Core.Interface;

public interface ISkillRepository : IGenericRepository<Skill, int>
{
    Task<List<Skill>> GetUserSkillsAsync(int userId);
    Task<bool> ToggleSkillStatusAsync(int id, bool isEnabled);
    Task<bool> UpdatePriorityAsync(int id, int priority);

    Task<List<Skill>> GetUserSkillsByIdsAsync(int userId, List<int> ids, CancellationToken ct = default);
}
