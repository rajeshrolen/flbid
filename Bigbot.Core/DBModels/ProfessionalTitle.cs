using System;
using System.Collections.Generic;

namespace Bigbot.Core.DBModels;

public partial class ProfessionalTitle
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string? Category { get; set; }

    public bool? IsActive { get; set; }

    public int? DisplayOrder { get; set; }

    public DateTime? CreatedAt { get; set; }
}
