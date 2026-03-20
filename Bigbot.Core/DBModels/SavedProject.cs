using System;
using System.Collections.Generic;

namespace Bigbot.Core.DBModels;

public partial class SavedProject
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int ProjectId { get; set; }

    public DateTime SavedAt { get; set; }

    public string? Notes { get; set; }

    public virtual Project Project { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
