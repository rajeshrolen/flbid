using System;
using System.Collections.Generic;

namespace Bigbot.Core.DBModels;

public partial class Freelancerauthtoken
{
    public ulong Id { get; set; }

    public string AppUserId { get; set; } = null!;

    public long? FreelancerUserId { get; set; }

    public string AccessToken { get; set; } = null!;

    public string? RefreshToken { get; set; }

    public DateTime ExpiresAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }
}
