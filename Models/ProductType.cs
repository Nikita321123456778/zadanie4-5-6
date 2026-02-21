using System;
using System.Collections.Generic;

namespace _3_4.Models;

public partial class ProductType
{
    public int PiroductTypeId { get; set; }

    public string ProductTypeName { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
