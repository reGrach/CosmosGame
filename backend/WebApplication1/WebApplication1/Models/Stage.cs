using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class Stage
{
    public int Id { get; set; }

    public string? Title { get; set; }

    public string? Speakers { get; set; }

    public virtual ICollection<Trek> Treks { get; set; } = new List<Trek>();
}
