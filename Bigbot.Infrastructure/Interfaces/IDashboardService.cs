using Bigbot.Infrastructure.CustomModal.Models;

namespace Bigbot.Infrastructure.Interfaces;

public interface IDashboardService
{
    Task<DashboardStatsDto> GetStatsAsync(int userId);
    Task<List<RecentActivityDto>> GetRecentActivityAsync(int userId, int count = 10);
}
