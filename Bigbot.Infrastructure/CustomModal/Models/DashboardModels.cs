namespace Bigbot.Infrastructure.CustomModal.Models;

public class DashboardStatsDto
{
    public int TotalBids { get; set; }
    public int BidsToday { get; set; }
    public int ActiveSkills { get; set; }
    public int AiCreditsRemaining { get; set; }
    public double WinRate { get; set; }
    public decimal AverageBidAmount { get; set; }
}

public class RecentActivityDto
{
    public string ActivityType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
}

public class RecentProjectDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Budget { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<string> Skills { get; set; } = new();
    public string Status { get; set; } = string.Empty;
}
