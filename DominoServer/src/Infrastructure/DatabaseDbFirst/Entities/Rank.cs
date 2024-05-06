using System;
using System.Collections.Generic;

namespace Infrastructure.DatabaseDbFirst.Entities;

public partial class Rank
{
    public long RankId { get; set; }

    public string RankName { get; set; } = null!;

    public int MinPoints { get; set; }

    public virtual ICollection<Score> Scores { get; set; } = new List<Score>();
}
