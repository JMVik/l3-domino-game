using System;
using System.Collections.Generic;

namespace Infrastructure.DatabaseDbFirst.Entities;

public partial class Move
{
    public int GameId { get; set; }

    public int MoverId { get; set; }

    public int PlayerId { get; set; }

    public string DomType { get; set; } = null!;

    public DateTime MoveTime { get; set; }

    public string? MoveType { get; set; }

    public virtual GameEntity Game { get; set; } = null!;
}
