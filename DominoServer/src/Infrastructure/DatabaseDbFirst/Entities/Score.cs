using System;
using System.Collections.Generic;

namespace Infrastructure.DatabaseDbFirst.Entities;

public partial class Score
{
    public long UserId { get; set; }

    public int PointsTotal { get; set; }

    public long RankId { get; set; }

    public virtual Rank Rank { get; set; } = null!;

    public virtual UserEntity User { get; set; } = null!;
}
