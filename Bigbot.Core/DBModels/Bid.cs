using System;
using System.Collections.Generic;

namespace Bigbot.Core.DBModels;

public partial class Bid
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int ProjectId { get; set; }

    public string? ExternalBidId { get; set; }

    public decimal BidAmount { get; set; }

    public string? Currency { get; set; }

    public int DeliveryDays { get; set; }

    public string Proposal { get; set; } = null!;

    public bool? IsAiGenerated { get; set; }

    public bool? IsSealed { get; set; }

    public bool? IsAutoBid { get; set; }

    public string? Status { get; set; }

    public DateTime SubmittedAt { get; set; }

    public DateTime? RespondedAt { get; set; }

    public string? ClientFeedback { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Project Project { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
