using Bigbot.Core.Interface;
using Bigbot.Core.DBModels;
using Bigbot.Infrastructure.CustomModal.Models;
using Microsoft.EntityFrameworkCore;
using Bigbot.Infrastructure.Interfaces;


namespace Bigbot.Infrastructure.Services;

public class DashboardService : IDashboardService
{
    private readonly IBidRepository _bidRepository;
    private readonly ISkillRepository _skillRepository;
    private readonly IUserRepository _userRepository;

    public DashboardService(
        IBidRepository bidRepository,
        ISkillRepository skillRepository,
        IUserRepository userRepository)
    {
        _bidRepository = bidRepository;
        _skillRepository = skillRepository;
        _userRepository = userRepository;
    }

    public async Task<DashboardStatsDto> GetStatsAsync(int userId)
    {
        var today = DateTime.UtcNow.Date;
        var bids = await _bidRepository.GetUserBidsAsync(userId);
        var skills = await _skillRepository.GetUserSkillsAsync(userId);
        var user = await _userRepository.GetByIdAsync(userId);

        return new DashboardStatsDto
        {
            TotalBids = bids.Count,
            BidsToday = bids.Count(b => b.SubmittedAt >= today),
            ActiveSkills = skills.Count(s => (bool)s.IsEnabled),
            AiCreditsRemaining = user?.AiCreditsRemaining ?? 0,
            WinRate = 0,
            AverageBidAmount = bids.Any() ? bids.Average(b => b.BidAmount) : 0
        };
    }

    public async Task<List<RecentActivityDto>> GetRecentActivityAsync(int userId, int count = 10)
    {
        var bids = await _bidRepository.GetUserBidsAsync(userId);
        return bids.Take(count).Select(b => new RecentActivityDto
        {
            ActivityType = "BidPlaced",
            Description = $"Placed bid of {b.Currency} {b.BidAmount}",
            Timestamp = b.SubmittedAt
        }).ToList();
    }
}
