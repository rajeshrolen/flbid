namespace Bigbot.Infrastructure.CustomModal.Models;

public class UserModal    
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;

    // Personal Information
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Country { get; set; }
    public string? ProfessionalTitle { get; set; }
    public int? YearsOfExperience { get; set; }
    public decimal? HourlyRate { get; set; }

    // Freelancer Integration
    public string? FreelancerUsername { get; set; }
    public string? FreelancerApiKey { get; set; }
    public string? FreelancerOAuthToken { get; set; }
    public DateTime? LastSyncDate { get; set; }

    // Subscription
    public string? SubscriptionPlan { get; set; }
    public DateTime? SubscriptionExpiryDate { get; set; }
    public int AiCreditsRemaining { get; set; } = 0;

    // Auto-Bidding Settings
    public bool AutoBiddingEnabled { get; set; }
    public bool UseAiGeneratedBids { get; set; }
    public bool UseSealedBids { get; set; }
    public int MaxBidsPerDay { get; set; } = 50;
    public int MaxBidsPerHour { get; set; } = 10;
    public int MinTimeBetweenBids { get; set; } = 30;

    // Audit Fields
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsActive { get; set; } = true;
}

public class UserSettings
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

public class UserProfile
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public decimal? HourlyRate { get; set; }
    public List<string> Skills { get; set; } = new();
}
