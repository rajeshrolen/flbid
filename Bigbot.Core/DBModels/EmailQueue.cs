using System;
using System.Collections.Generic;

namespace Bigbot.Core.DBModels;

public partial class EmailQueue
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public string ToEmail { get; set; } = null!;

    public string Subject { get; set; } = null!;

    public string Body { get; set; } = null!;

    public string? EmailType { get; set; }

    public string? Status { get; set; }

    public int? Attempts { get; set; }

    public DateTime? LastAttemptAt { get; set; }

    public DateTime? SentAt { get; set; }

    public string? ErrorMessage { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User? User { get; set; }
}
