using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class StageInTrek
{
    public int Id { get; set; }

    public int GameId { get; set; }

    public int TeamId { get; set; }

    public int Score { get; set; }

    public virtual Game Game { get; set; } = null!;

    public virtual Team Team { get; set; } = null!;

    public virtual ICollection<Trek> Treks { get; set; } = new List<Trek>();
}
