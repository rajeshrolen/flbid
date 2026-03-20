using Bigbot.Core.Interface;
using Bigbot.Core.DBModels;
using Bigbot.Infrastructure.CustomModal.Models;
using Microsoft.EntityFrameworkCore;
using Bigbot.Infrastructure.Interfaces;



namespace Bigbot.Infrastructure.Services;

public class SkillService : ISkillService
{
    private readonly ISkillRepository _skillRepository;

    public SkillService(ISkillRepository skillRepository)
    {
        _skillRepository = skillRepository;
    }

    public async Task<List<SkillDto>> GetUserSkillsAsync(int userId)
    {
        var DBModels = await _skillRepository.GetUserSkillsAsync(userId);
        return DBModels.Select(MapToDto).ToList();
    }

    public async Task<SkillDto?> GetSkillByIdAsync(int id)
    {
        var entity = await _skillRepository.GetByIdAsync(id);
        if (entity == null) return null;

        return MapToDto(entity);
    }

    public async Task<SkillDto> CreateSkillAsync(CreateSkillDto dto)
    {
        var entity = new Skill
        {
            UserId = dto.UserId,
            SkillName = dto.SkillName,
            IsEnabled = dto.IsEnabled,
            Priority = dto.Priority,
        };

        await _skillRepository.AddAsync(entity);
        await _skillRepository.SaveChangesAsync();

        return MapToDto(entity);
    }

    public async Task<SkillStatsDto> GetSkillStatsAsync(int userId)
    {
        var skills = await _skillRepository.GetUserSkillsAsync(userId);
        
        return new SkillStatsDto
        {
            TotalSkills = skills.Count,
            EnabledSkills = skills.Count(s => (bool)s.IsEnabled),
            DisabledSkills = skills.Count(s => (bool)!s.IsEnabled),
            AveragePriority = (double)(skills.Any() ? skills.Average(s => s.Priority) : 0)
        };
    }

    public async Task<bool> ToggleSkillAsync(int id, bool isEnabled)
    {
        return await _skillRepository.ToggleSkillStatusAsync(id, isEnabled);
    }

    public async Task<bool> UpdatePriorityAsync(int id, int priority)
    {
        return await _skillRepository.UpdatePriorityAsync(id, priority);
    }

    public async Task<bool> DeleteSkillAsync(int id)
    {
        var entity = await _skillRepository.GetByIdAsync(id);
        if (entity == null) return false;

        _skillRepository.Delete(entity);
        await _skillRepository.SaveChangesAsync();

        return true;
    }

    public async Task<List<string>> SyncSkillsAsync(int userId)
    {
        return new List<string>();
    }

    private SkillDto MapToDto(Skill entity)
    {
        return new SkillDto
        {
            Id = entity.Id,
            UserId = entity.UserId,
            SkillName = entity.SkillName,
            IsEnabled = (bool)entity.IsEnabled,
            Priority = (int)entity.Priority,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };
    }
}
