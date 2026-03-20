using Bigbot.Core.DBModels;
using Bigbot.Core.Interface;
using Microsoft.EntityFrameworkCore;

namespace Bigbot.Core.Repositories;

public class SkillRepository : GenericRepository<Skill, int>, ISkillRepository
{
    public SkillRepository(BigbotContext context) : base(context)
    {
    }

    public async Task<List<Skill>> GetUserSkillsAsync(int userId)
    {
        return await _dbSet.Where(s => s.UserId == userId).ToListAsync();


    }

    public async Task<bool> ToggleSkillStatusAsync(int id, bool isEnabled)
    {
        var skill = await GetByIdAsync(id);
        if (skill == null) return false;

        skill.IsEnabled = isEnabled;
        skill.UpdatedAt = DateTime.UtcNow;

        _dbSet.Update(skill);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdatePriorityAsync(int id, int priority)
    {
        var skill = await GetByIdAsync(id);
        if (skill == null) return false;

        skill.Priority = priority;
        skill.UpdatedAt = DateTime.UtcNow;

        _dbSet.Update(skill);
        await _context.SaveChangesAsync();
        return true;
    }


    public Task<List<Skill>> GetUserSkillsByIdsAsync(int userId, List<int> ids, CancellationToken ct = default)
    {
        return _dbSet
            .Where(s => s.UserId == userId && ids.Contains(s.Id))
            .ToListAsync(ct);
    }
}
