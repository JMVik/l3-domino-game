using System;
using System.Collections.Generic;

namespace Infrastructure.DatabaseDbFirst.Entities;

public partial class Tourneysignup
{
    public long TourneyId { get; set; }

    public long UserId { get; set; }

    public virtual Tourney Tourney { get; set; } = null!;

    public virtual UserEntity User { get; set; } = null!;
}
