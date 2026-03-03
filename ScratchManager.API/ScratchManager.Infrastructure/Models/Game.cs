using System;
using System.Collections.Generic;

namespace ScratchManager.Infrastructure.Models;

public partial class Game
{
    public int Id { get; set; }

    public int IdClient { get; set; }

    public int IdRule { get; set; }

    public string Name { get; set; } = null!;

    public string Prefix { get; set; } = null!;

    public bool? UploadFilePrizeDistribution { get; set; }

    public bool? IsExpanded { get; set; }

    public bool? IsActive { get; set; }

    public virtual Client IdClientNavigation { get; set; } = null!;

    public virtual Rule IdRuleNavigation { get; set; } = null!;

    public virtual PrintingParameter? PrintingParameter { get; set; }

    public virtual ICollection<SpareBatch> SpareBatches { get; set; } = new List<SpareBatch>();
}
