using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class Team
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public float Score { get; set; }

    public virtual ICollection<StageInTrek> StageInTreks { get; set; } = new List<StageInTrek>();
}
