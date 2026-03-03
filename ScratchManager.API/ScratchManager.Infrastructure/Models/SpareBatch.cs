using System;
using System.Collections.Generic;

namespace ScratchManager.Infrastructure.Models;

public partial class SpareBatch
{
    public int Id { get; set; }

    public int IdGame { get; set; }

    public string BatchType { get; set; } = null!;

    public string Prefix { get; set; } = null!;

    public bool? Closed { get; set; }

    public bool? VerifiedNonCompliant { get; set; }

    public bool? InPrinting { get; set; }

    public bool? Printed { get; set; }

    public bool? VerifiedReplacement { get; set; }

    public virtual Game IdGameNavigation { get; set; } = null!;

    public virtual ICollection<Spare> Spares { get; set; } = new List<Spare>();
}
