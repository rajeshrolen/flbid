using System;
using System.Collections.Generic;

namespace Bigbot.Core.DBModels;

public partial class Freelancerproject
{
    public long ProjectId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string? SeoUrl { get; set; }

    public decimal? BudgetMin { get; set; }

    public decimal? BudgetMax { get; set; }

    public string? CurrencyCode { get; set; }

    public DateTime LastSeenUtc { get; set; }
}
