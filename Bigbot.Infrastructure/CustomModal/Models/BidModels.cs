namespace Bigbot.Infrastructure.CustomModal.Models;

public class BidDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ProjectId { get; set; }
    public string? ExternalBidId { get; set; }
    public decimal BidAmount { get; set; }
    public string Currency { get; set; } = "USD";
    public int DeliveryDays { get; set; }
    public string Proposal { get; set; } = string.Empty;
    public bool IsAiGenerated { get; set; }
    public bool IsSealed { get; set; }
    public bool IsAutoBid { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime SubmittedAt { get; set; }
}

public class ProjectDto
{
    public int Id { get; set; }
    public string ExternalProjectId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal? BudgetMin { get; set; }
    public decimal? BudgetMax { get; set; }
    public string Currency { get; set; } = "USD";
    public DateTime CreatedAt { get; set; }
    public List<string> Skills { get; set; } = new();
}


public class BidProposal
{
    public decimal Amount { get; set; }
    public string CoverLetter { get; set; } = string.Empty;
    public int EstimatedDays { get; set; }
    public string Notes { get; set; } = string.Empty;
    public List<string> StrategyPoints { get; set; } = new();
}

public class ProjectFilters
{
    public string? Skills { get; set; }
    public decimal? MinBudget { get; set; }
    public decimal? MaxBudget { get; set; }
    public string? Category { get; set; }
    public string? ProjectType { get; set; } // Fixed/Hourly
}

public class AiBidResult
{
    public string ProposalText { get; set; } = null!;
    public decimal Amount { get; set; }
    public int PeriodDays { get; set; }
}
