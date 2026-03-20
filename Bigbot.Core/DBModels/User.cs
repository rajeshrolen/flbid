using System;
using System.Collections.Generic;

namespace Bigbot.Core.DBModels;

public partial class User
{
    public int Id { get; set; }

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? PhoneNumber { get; set; }

    public string? Country { get; set; }

    public string? ProfessionalTitle { get; set; }

    public int? YearsOfExperience { get; set; }

    public decimal? HourlyRate { get; set; }

    public string? FreelancerUsername { get; set; }

    public string? FreelancerApiKey { get; set; }

    public string? FreelancerOauthToken { get; set; }

    public DateTime? LastSyncDate { get; set; }

    public string? SubscriptionPlan { get; set; }

    public DateTime? SubscriptionExpiryDate { get; set; }

    public int? AiCreditsRemaining { get; set; }

    public bool? AutoBiddingEnabled { get; set; }

    public bool? UseAiGeneratedBids { get; set; }

    public bool? UseSealedBids { get; set; }

    public int? MaxBidsPerDay { get; set; }

    public int? MaxBidsPerHour { get; set; }

    public int? MinTimeBetweenBids { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<ActivityLog> ActivityLogs { get; set; } = new List<ActivityLog>();

    public virtual ICollection<ApiRateLimit> ApiRateLimits { get; set; } = new List<ApiRateLimit>();

    public virtual ICollection<Bid> Bids { get; set; } = new List<Bid>();

    public virtual ICollection<EmailQueue> EmailQueues { get; set; } = new List<EmailQueue>();

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public virtual ICollection<PaymentTransaction> PaymentTransactions { get; set; } = new List<PaymentTransaction>();

    public virtual ICollection<SavedProject> SavedProjects { get; set; } = new List<SavedProject>();

    public virtual ICollection<Skill> Skills { get; set; } = new List<Skill>();

    public virtual UserSetting? UserSetting { get; set; }
}
