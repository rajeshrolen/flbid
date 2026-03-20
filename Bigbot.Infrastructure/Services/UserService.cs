using Bigbot.Core.Interface;
using Bigbot.Core.DBModels;
using Bigbot.Infrastructure.CustomModal.Models;
using Microsoft.EntityFrameworkCore;
using Bigbot.Infrastructure.Interfaces;


namespace Bigbot.Infrastructure.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IUserSettingRepository _userSettingRepository;

    public UserService(IUserRepository userRepository, IUserSettingRepository userSettingRepository)
    {
        _userRepository = userRepository;
        _userSettingRepository = userSettingRepository;
    }

    public async Task<UserModal?> GetUserByIdAsync(int userId)
    {
        var entity = await _userRepository.GetByIdAsync(userId);
        if (entity == null) return null;

        return MapToDto(entity);
    }

    public async Task<UserModal?> GetUserByEmailAsync(string email)
    {
        var entity = await _userRepository.GetByEmailAsync(email);
        if (entity == null) return null;

        return MapToDto(entity);
    }

    public async Task<(UserModal? User, string? PasswordHash)> GetUserByEmailWithPasswordAsync(string email)
    {
        var entity = await _userRepository.GetByEmailAsync(email);
        if (entity == null) return (null, null);

        return (MapToDto(entity), entity.PasswordHash);
    }

    public async Task<UserModal> CreateUserAsync(User user, string password, string? firstName = null, string? lastName = null)
    {
        var entity = new User
        {
            Email = user.Email,
            PasswordHash = password,
            FirstName = firstName ?? user.FirstName ?? string.Empty,
            LastName = lastName ?? user.LastName ?? string.Empty,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _userRepository.AddAsync(entity);
        await _userRepository.SaveChangesAsync();

        return MapToDto(entity);
    }

    public async Task<UserSettings?> GetUserSettingsAsync(int userId)
    {
        var entity = await _userSettingRepository.GetByUserIdAsync(userId);
        if (entity == null) return null;

        return new UserSettings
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

    public async Task UpdateUserAsync(UserModal user)
    {
        var entity = await _userRepository.GetByIdAsync(user.Id);
        if (entity != null)
        {
            entity.FirstName = user.FirstName ?? entity.FirstName;
            entity.LastName = user.LastName ?? entity.LastName;
            entity.PhoneNumber = user.PhoneNumber ?? entity.PhoneNumber;
            entity.Country = user.Country ?? entity.Country;
            entity.ProfessionalTitle = user.ProfessionalTitle ?? entity.ProfessionalTitle;
            entity.YearsOfExperience = user.YearsOfExperience ?? entity.YearsOfExperience;
            entity.HourlyRate = user.HourlyRate ?? entity.HourlyRate;
            entity.UpdatedAt = DateTime.UtcNow;

            _userRepository.Update(entity);
            await _userRepository.SaveChangesAsync();
        }
    }

    private UserModal MapToDto(User entity)
    {
        return new UserModal
        {
            Id = entity.Id,
            Email = entity.Email,
            FirstName = entity.FirstName,
            LastName = entity.LastName,
            PhoneNumber = entity.PhoneNumber,
            Country = entity.Country,
            ProfessionalTitle = entity.ProfessionalTitle,
            YearsOfExperience = entity.YearsOfExperience,
            HourlyRate = entity.HourlyRate,
            FreelancerUsername = entity.FreelancerUsername,
            SubscriptionPlan = entity.SubscriptionPlan,
            AiCreditsRemaining = (int)entity.AiCreditsRemaining,
            AutoBiddingEnabled = (bool)entity.AutoBiddingEnabled,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt,
            IsActive = (bool)entity.IsActive
        };
    }
}
