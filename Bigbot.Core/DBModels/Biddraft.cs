using System;
using System.Collections.Generic;

namespace Bigbot.Core.DBModels;

public partial class Biddraft
{
    public ulong Id { get; set; }

    public long ProjectId { get; set; }

    public string ProposalText { get; set; } = null!;

    public decimal Amount { get; set; }

    public int PeriodDays { get; set; }

    public int MilestonePercentage { get; set; }

    public int Status { get; set; }

    public long? FreelancerBidId { get; set; }

    public string? LastError { get; set; }

    public DateTime CreatedAtUtc { get; set; }
}
