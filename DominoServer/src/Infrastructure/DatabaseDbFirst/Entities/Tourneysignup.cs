using System;
using System.Collections.Generic;

namespace Infrastructure.DatabaseDbFirst.Entities;

public partial class Tourneysignup
{
    public int TourneyId { get; set; }

    public int UserId { get; set; }

    public virtual Tourney Tourney { get; set; } = null!;

    public virtual UserEntity User { get; set; } = null!;
}
