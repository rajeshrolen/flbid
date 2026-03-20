namespace Bigbot.Infrastructure.CustomModal.Models;

public class FreelancerUserResponse
{
    public string Status { get; set; } = string.Empty;
    public FreelancerUser? Result { get; set; }
}

public class FreelancerUser
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Country { get; set; }
    public decimal? HourlyRate { get; set; }
}

public class FreelancerProjectModal
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal? BudgetMin { get; set; }
    public decimal? BudgetMax { get; set; }
    public string Currency { get; set; } = "USD";
    public string? Type { get; set; }
    public List<string> Jobs { get; set; } = new();
    public FreelancerOwner? Owner { get; set; }
    public DateTime? SubmitDate { get; set; }
}

public class FreelancerProjectDetails
{
    public int Id { get; set; }
    public string ExternalProjectId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal? BudgetMin { get; set; }
    public decimal? BudgetMax { get; set; }
    public string Currency { get; set; } = "USD";
    public string? Type { get; set; }
    public List<FreelancerJob> Jobs { get; set; } = new();
    public FreelancerOwner? Owner { get; set; }
    public DateTime? SubmitDate { get; set; }
    public int? BidCount { get; set; }
    public decimal? AverageBid { get; set; }
}

public class FreelancerJob
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class FreelancerOwner
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string? Country { get; set; }
    public decimal? Rating { get; set; }
    public int? ReviewCount { get; set; }
    public bool? PaymentVerified { get; set; }
}

public class FreelancerBidResponse
{
    public string Status { get; set; } = string.Empty;
    public FreelancerBidResult? Result { get; set; }
}

public class FreelancerBidResult
{
    public int BidId { get; set; }
    public int ProjectId { get; set; }
    public decimal Amount { get; set; }
}

public class FreelancerBid
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime? SubmitDate { get; set; }
}

public class FreelancerProjectsResponse
{
    public string Status { get; set; } = string.Empty;
    public List<FreelancerProjectModal>? Result { get; set; }
}

public class FreelancerProjectDetailsResponse
{
    public string Status { get; set; } = string.Empty;
    public FreelancerProjectDetails? Result { get; set; }
}

public class FreelancerBidsResponse
{
    public string Status { get; set; } = string.Empty;
    public List<FreelancerBid>? Result { get; set; }
}


public class FreelancerProjectDto
{
    public long ProjectId { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public string? SeoUrl { get; set; }
    public decimal? BudgetMin { get; set; }
    public decimal? BudgetMax { get; set; }
    public string? CurrencyCode { get; set; }
}

public class ProjectSyncBySkillsRequest
{
    public int UserId { get; set; }
    public string AppUserId { get; set; } = null!;

    // the user-selected skill rows (ids) from your Skills table
    public List<int> SkillIds { get; set; } = new();

    public int Limit { get; set; } = 50;
}


