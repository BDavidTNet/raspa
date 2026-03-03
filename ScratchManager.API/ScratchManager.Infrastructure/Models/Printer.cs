using System;
using System.Collections.Generic;

namespace ScratchManager.Infrastructure.Models;

public partial class Printer
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string SharedForlderPath { get; set; } = null!;

    public string SharedFolderUser { get; set; } = null!;

    public string SharedForderPassword { get; set; } = null!;

    public string IvSharedForlderPath { get; set; } = null!;

    public string IvSharedFolderUser { get; set; } = null!;

    public string IvSharedForderPassword { get; set; } = null!;

    public bool IsActive { get; set; }

}
