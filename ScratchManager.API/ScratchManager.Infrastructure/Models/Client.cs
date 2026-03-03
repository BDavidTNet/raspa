using System;
using System.Collections.Generic;

namespace ScratchManager.Infrastructure.Models;

public partial class Client
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Prefix { get; set; } = null!;

    public bool IsActive { get; set; }

    public virtual ICollection<Game> Games { get; set; } = new List<Game>();
}
