using System;
using System.Collections.Generic;

namespace Bigbot.Core.DBModels;

public partial class UserStatistic
{
    public int UserId { get; set; }

    public string Email { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public long TotalBids { get; set; }

    public long BidsAccepted { get; set; }

    public long BidsPending { get; set; }

    public long BidsRejected { get; set; }

    public decimal? TotalEarnings { get; set; }

    public decimal? WinRatePercentage { get; set; }
}
