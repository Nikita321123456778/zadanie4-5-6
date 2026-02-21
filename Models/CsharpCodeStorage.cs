using System;
using System.Collections.Generic;

namespace _3_4.Models;

public partial class CsharpCodeStorage
{
    public int Id { get; set; }

    public string? FormName { get; set; }

    public string? CodeText { get; set; }

    public string? Description { get; set; }
}
