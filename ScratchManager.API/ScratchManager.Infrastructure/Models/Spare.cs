using System;
using System.Collections.Generic;

namespace ScratchManager.Infrastructure.Models;

public partial class Spare
{
    public int Id { get; set; }

    public int IdSpareBatch { get; set; }

    public int RowGroup { get; set; }

    public string InitialCardCode { get; set; } = null!;

    public string FinalCardCode { get; set; } = null!;

    public int Version { get; set; }

    public bool? VerifiedNonCompliant { get; set; }

    public bool? VerifiedReplacement { get; set; }

    public bool? VerifiedInterspersed { get; set; }

    public virtual SpareBatch IdSpareBatchNavigation { get; set; } = null!;
}
