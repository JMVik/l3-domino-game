using System;
using System.Collections.Generic;

namespace Infrastructure.DatabaseDbFirst.Entities;

public partial class Move
{
    public long GameId { get; set; }

    public long MoverId { get; set; }

    public long PlayerId { get; set; }

    public string DomType { get; set; } = null!;

    public DateTime MoveTime { get; set; }

    public string? MoveType { get; set; }

    public virtual GameEntity Game { get; set; } = null!;
}
