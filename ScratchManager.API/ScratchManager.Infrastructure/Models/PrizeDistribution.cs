using System;
using System.Collections.Generic;

namespace ScratchManager.Infrastructure.Models;

public partial class PrizeDistribution
{
    public int Id { get; set; }

    public int IdGame { get; set; }

    public int PrizeCode { get; set; }

    public int Priority { get; set; }

    public string StoreCode { get; set; } = null!;

    public string StoreName { get; set; } = null!;

    public string DeliveryCity { get; set; } = null!;

    public string DistributionCity { get; set; } = null!;

    public int TotalPrizes { get; set; }
}
