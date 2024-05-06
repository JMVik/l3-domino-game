using System;
using System.Collections.Generic;

namespace Infrastructure.DatabaseDbFirst.Entities;

public partial class Report
{
    public long RepId { get; set; }

    public long CombinantId { get; set; }

    public long OffenderId { get; set; }

    public DateTime DateReport { get; set; }

    public string Reason { get; set; } = null!;
}
