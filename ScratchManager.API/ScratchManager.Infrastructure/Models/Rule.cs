using System;
using System.Collections.Generic;

namespace ScratchManager.Infrastructure.Models;

public partial class Rule
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public bool? IsActive { get; set; }

    public virtual ICollection<Game> Games { get; set; } = new List<Game>();
}
