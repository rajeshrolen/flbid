using System;
using System.Collections.Generic;

namespace Bigbot.Core.DBModels;

public partial class Project
{
    public int Id { get; set; }

    public string ExternalProjectId { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public decimal? MinBudget { get; set; }

    public decimal? MaxBudget { get; set; }

    public string? Currency { get; set; }

    public string? ProjectType { get; set; }

    public string? ClientName { get; set; }

    public string? ClientCountry { get; set; }

    public decimal? ClientRating { get; set; }

    public int? ClientReviewCount { get; set; }

    public bool? IsClientPaymentVerified { get; set; }

    public decimal? ClientTotalSpent { get; set; }

    public string? RequiredSkills { get; set; }

    public DateTime? PostedDate { get; set; }

    public DateTime? EndDate { get; set; }

    public int? BidCount { get; set; }

    public decimal? AverageBid { get; set; }

    public string? Status { get; set; }

    public bool? MatchesFilters { get; set; }

    public int? MatchScore { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<Bid> Bids { get; set; } = new List<Bid>();

    public virtual ICollection<SavedProject> SavedProjects { get; set; } = new List<SavedProject>();
}
