using System;
using System.Collections.Generic;

namespace Bigbot.Core.DBModels;

public partial class ApiRateLimit
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string Endpoint { get; set; } = null!;

    public int? RequestCount { get; set; }

    public DateTime? LastRequestAt { get; set; }

    public DateTime ResetAt { get; set; }

    public virtual User User { get; set; } = null!;
}
