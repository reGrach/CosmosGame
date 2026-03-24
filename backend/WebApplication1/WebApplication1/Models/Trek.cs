using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class Trek
{
    public int Id { get; set; }

    public int StageId { get; set; }

    public int StagInTrekId { get; set; }

    public int OrderNumber { get; set; }

    public virtual StageInTrek StagInTrek { get; set; } = null!;

    public virtual Stage Stage { get; set; } = null!;
}
