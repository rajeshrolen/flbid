using System;
using System.Collections.Generic;

namespace Bigbot.Core.DBModels;

public partial class UserSetting
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string? RequiredSkills { get; set; }

    public decimal? MinBudget { get; set; }

    public decimal? MaxBudget { get; set; }

    public string? PreferredCountries { get; set; }

    public string? ExcludedKeywords { get; set; }

    public string? IncludedKeywords { get; set; }

    public string? ProjectTypes { get; set; }

    public decimal? MinClientRating { get; set; }

    public bool? OnlyPaymentVerified { get; set; }

    public int? MinClientReviews { get; set; }

    public string? AiModel { get; set; }

    public string? ProposalTone { get; set; }

    public string? PortfolioLinks { get; set; }

    public string? ExperienceSummary { get; set; }

    public string? CustomAiInstructions { get; set; }

    public string? Timezone { get; set; }

    public TimeOnly? ActiveHoursStart { get; set; }

    public TimeOnly? ActiveHoursEnd { get; set; }

    public string? ActiveDays { get; set; }

    public bool? EmailNotifications { get; set; }

    public bool? BidStatusUpdates { get; set; }

    public bool? NewProjectAlerts { get; set; }

    public bool? WeeklyReports { get; set; }

    public bool? MarketingEmails { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual User User { get; set; } = null!;
}
