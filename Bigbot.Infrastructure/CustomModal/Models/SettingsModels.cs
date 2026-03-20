namespace Bigbot.Infrastructure.CustomModal.Models;

public class SettingsDto
{
    public int UserId { get; set; }
    public string? RequiredSkills { get; set; }
    public decimal? MinBudget { get; set; }
    public decimal? MaxBudget { get; set; }
    public string? PreferredCountries { get; set; }
    public string? ExcludedKeywords { get; set; }
    public string? ProjectTypes { get; set; }
    public decimal? MinClientRating { get; set; }
    public bool OnlyPaymentVerified { get; set; }
    public int? MinClientReviews { get; set; }
    public string? AiModel { get; set; } = "gpt-4";
    public string? ProposalTone { get; set; } = "Professional";
    public string? PortfolioLinks { get; set; }
    public string? ExperienceSummary { get; set; }
    public string? CustomAiInstructions { get; set; }
    public string? Timezone { get; set; }
    public TimeOnly? ActiveHoursStart { get; set; }
    public TimeOnly? ActiveHoursEnd { get; set; }
    public string? ActiveDays { get; set; }
}

public class UpdateSettingsDto : SettingsDto { }
