using System;
using System.Collections.Generic;

namespace _3_4.Models;

public partial class Product
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public int ProductTypeId { get; set; }

    public int ProduictPrice { get; set; }

    public decimal ProcuctMinCount { get; set; }

    public virtual ProductType ProductType { get; set; } = null!;

    public virtual ICollection<SellHiistory> SellHiistories { get; set; } = new List<SellHiistory>();
}
