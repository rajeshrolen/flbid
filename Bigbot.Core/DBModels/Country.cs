using System;
using System.Collections.Generic;

namespace Bigbot.Core.DBModels;

public partial class Country
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Code { get; set; }

    public bool? IsActive { get; set; }

    public int? DisplayOrder { get; set; }

    public DateTime? CreatedAt { get; set; }
}
