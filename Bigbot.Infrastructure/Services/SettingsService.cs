using Bigbot.Core.Interface;
using Bigbot.Core.DBModels;
using Bigbot.Infrastructure.CustomModal.Models;
using Microsoft.EntityFrameworkCore;
using Bigbot.Infrastructure.Interfaces;



namespace Bigbot.Infrastructure.Services;

public class SettingsService : ISettingsService
{
    private readonly IUserSettingRepository _userSettingRepository;
    private readonly IUserRepository _userRepository;

    public SettingsService(IUserSettingRepository userSettingRepository, IUserRepository userRepository)
    {
        _userSettingRepository = userSettingRepository;
        _userRepository = userRepository;
    }

    public async Task<SettingsDto?> GetSettingsAsync(int userId)
    {
        var entity = await _userSettingRepository.GetByUserIdAsync(userId);
        if (entity == null) return null;

        return new SettingsDto
        {
            UserId = entity.UserId,
            RequiredSkills = entity.RequiredSkills,
            MinBudget = entity.MinBudget,
            MaxBudget = entity.MaxBudget,
            PreferredCountries = entity.PreferredCountries,
            ExcludedKeywords = entity.ExcludedKeywords,
            ProjectTypes = entity.ProjectTypes,
            MinClientRating = entity.MinClientRating,
            OnlyPaymentVerified = (bool)entity.OnlyPaymentVerified,
            MinClientReviews = entity.MinClientReviews,
            AiModel = entity.AiModel,
            ProposalTone = entity.ProposalTone,
            PortfolioLinks = entity.PortfolioLinks,
            ExperienceSummary = entity.ExperienceSummary,
            CustomAiInstructions = entity.CustomAiInstructions,
            Timezone = entity.Timezone,
            ActiveHoursStart = entity.ActiveHoursStart,
            ActiveHoursEnd = entity.ActiveHoursEnd,
            ActiveDays = entity.ActiveDays
        };
    }

    public async Task<bool> UpdateSettingsAsync(int userId, UpdateSettingsDto dto)
    {
        var entity = await _userSettingRepository.GetByUserIdAsync(userId);
        if (entity == null)
        {
            entity = new UserSetting { UserId = userId };
            await _userSettingRepository.AddAsync(entity);
        }

        entity.RequiredSkills = dto.RequiredSkills;
        entity.MinBudget = dto.MinBudget;
        entity.MaxBudget = dto.MaxBudget;
        entity.PreferredCountries = dto.PreferredCountries;
        entity.ExcludedKeywords = dto.ExcludedKeywords;
        entity.ProjectTypes = dto.ProjectTypes;
        entity.MinClientRating = dto.MinClientRating;
        entity.OnlyPaymentVerified = dto.OnlyPaymentVerified;
        entity.MinClientReviews = dto.MinClientReviews;
        entity.AiModel = dto.AiModel;
        entity.ProposalTone = dto.ProposalTone;
        entity.PortfolioLinks = dto.PortfolioLinks;
        entity.ExperienceSummary = dto.ExperienceSummary;
        entity.CustomAiInstructions = dto.CustomAiInstructions;
        entity.Timezone = dto.Timezone;
        entity.ActiveHoursStart = dto.ActiveHoursStart;
        entity.ActiveHoursEnd = dto.ActiveHoursEnd;
        entity.ActiveDays = dto.ActiveDays;
        entity.UpdatedAt = DateTime.UtcNow;

        _userSettingRepository.Update(entity);
        await _userSettingRepository.SaveChangesAsync();
        return true;
    }
}
