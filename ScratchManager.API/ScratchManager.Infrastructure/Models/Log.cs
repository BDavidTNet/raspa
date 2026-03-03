using System;
using System.Collections.Generic;

namespace ScratchManager.Infrastructure.Models;

public partial class Log
{
    public int Id { get; set; }

    public string? UserName { get; set; }

    public DateTime? DateTime { get; set; }

    public string? LogType { get; set; }

    public string? Ip { get; set; }

    public string? Action { get; set; }

    public string? Detail { get; set; }
}
