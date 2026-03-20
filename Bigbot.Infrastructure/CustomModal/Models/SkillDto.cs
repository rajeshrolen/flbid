namespace Bigbot.Infrastructure.CustomModal.Models;

public class SkillDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string SkillName { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }
    public int Priority { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class CreateSkillDto
{
    public int UserId { get; set; }
    public string SkillName { get; set; } = string.Empty;
    public bool IsEnabled { get; set; } = true;
    public int Priority { get; set; } = 0;
}

public class SkillStatsDto 
{
    public int TotalSkills { get; set; }
    public int EnabledSkills { get; set; }
    public int DisabledSkills { get; set; }
    public double AveragePriority { get; set; }
}
