using System;
using System.Collections.Generic;

namespace _3_4.Models;

public partial class Client
{
    public int ClientId { get; set; }

    public string ClientFirstName { get; set; } = null!;

    public string ClientLastName { get; set; } = null!;

    public string? CliientMiddleName { get; set; }

    public long ClientPhone { get; set; }

    public virtual ICollection<SellHiistory> SellHiistories { get; set; } = new List<SellHiistory>();
}
