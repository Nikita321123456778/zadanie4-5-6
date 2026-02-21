using System;
using System.Collections.Generic;

namespace _3_4.Models;

public partial class SellHiistory
{
    public int SellHiistoryId { get; set; }

    public int SellHiistoryProductId { get; set; }

    public int SellHiistorySellerId { get; set; }

    public int SellHiistoryClientId { get; set; }

    public DateTime SellHiistoryDateTime { get; set; }

    public virtual Client SellHiistoryClient { get; set; } = null!;

    public virtual Product SellHiistoryProduct { get; set; } = null!;

    public virtual Seller SellHiistorySeller { get; set; } = null!;
}
