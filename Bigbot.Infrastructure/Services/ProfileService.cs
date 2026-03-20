using Bigbot.Core.Interface;
using Bigbot.Infrastructure.Interfaces;
using Bigbot.Core.DBModels;
using Bigbot.Infrastructure.CustomModal.Models;
using Microsoft.EntityFrameworkCore;



namespace Bigbot.Infrastructure.Services;

public class ProfileService : IProfileService
{
    private readonly IUserRepository _userRepository;
    private readonly ISkillRepository _skillRepository;

    public ProfileService(IUserRepository userRepository, ISkillRepository skillRepository)
    {
        _userRepository = userRepository;
        _skillRepository = skillRepository;
    }

    public async Task<ProfileDto?> GetProfileAsync(int userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null) return null;

        return new ProfileDto
        {
            Id = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            PhoneNumber = user.PhoneNumber,
            Country = user.Country,
            ProfessionalTitle = user.ProfessionalTitle,
            YearsOfExperience = user.YearsOfExperience,
            HourlyRate = user.HourlyRate
        };
    }

    public async Task<bool> UpdateProfileAsync(int userId, UpdateProfileDto dto)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null) return false;

        user.FirstName = dto.FirstName ?? user.FirstName;
        user.LastName = dto.LastName ?? user.LastName;
        user.PhoneNumber = dto.PhoneNumber ?? user.PhoneNumber;
        user.Country = dto.Country ?? user.Country;
        user.ProfessionalTitle = dto.ProfessionalTitle ?? user.ProfessionalTitle;
        user.YearsOfExperience = dto.YearsOfExperience ?? user.YearsOfExperience;
        user.HourlyRate = dto.HourlyRate ?? user.HourlyRate;
        user.UpdatedAt = DateTime.UtcNow;

        _userRepository.Update(user);
        await _userRepository.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ChangePasswordAsync(int userId, ChangePasswordDto dto)
    {
        return await _userRepository.ChangePasswordAsync(userId, dto.CurrentPassword, dto.NewPassword);
    }
}
