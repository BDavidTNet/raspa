using System;
using System.Collections.Generic;

namespace ScratchManager.Infrastructure.Models;

public partial class PrintingParameter
{
    public int Id { get; set; }

    public int ColumnsPerSheet { get; set; }

    public int RowsPerSheet { get; set; }

    public int SheetsPerGroupPackage { get; set; }

    public int GroupPackagesPerCart { get; set; }

    public int CartPerBatch { get; set; }

    public virtual Game IdNavigation { get; set; } = null!;
}
