using System;
using System.Collections.Generic;

namespace _3_4.Models;

/// <summary>
/// Таблица для хранения кода C# с экзамена
/// </summary>
public partial class MyCsharpExamCode
{
    public int Id { get; set; }

    public string? FileName { get; set; }

    public string? FullCode { get; set; }

    public DateTime? CreatedAt { get; set; }
}
