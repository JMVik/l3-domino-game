using System;
using System.Collections.Generic;

namespace Infrastructure.DatabaseDbFirst.Entities;

public partial class Report
{
    public int RepId { get; set; }

    public int CombinantId { get; set; }

    public int OffenderId { get; set; }

    public DateTime DateReport { get; set; }

    public string Reason { get; set; } = null!;
}
