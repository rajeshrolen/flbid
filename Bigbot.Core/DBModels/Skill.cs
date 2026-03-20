using System;
using System.Collections.Generic;

namespace Bigbot.Core.DBModels;

public partial class Skill
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string SkillName { get; set; } = null!;

    public bool? IsEnabled { get; set; }

    public int? Priority { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual User User { get; set; } = null!;
}
