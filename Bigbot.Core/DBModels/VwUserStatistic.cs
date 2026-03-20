using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Bigbot.Core.DBModels;

[Keyless]
public partial class VwUserStatistic
{
    public int UserId { get; set; }

    [StringLength(255)]
    public string Email { get; set; } = null!;

    [StringLength(100)]
    public string FirstName { get; set; } = null!;

    [StringLength(100)]
    public string LastName { get; set; } = null!;

    public int? TotalBids { get; set; }

    public int? BidsAccepted { get; set; }

    public int? BidsPending { get; set; }

    [Column(TypeName = "decimal(38, 2)")]
    public decimal? TotalEarnings { get; set; }

    [Column(TypeName = "decimal(5, 2)")]
    public decimal? WinRatePercentage { get; set; }
}
