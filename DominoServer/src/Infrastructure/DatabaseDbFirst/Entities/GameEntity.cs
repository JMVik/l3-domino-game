using System;
using System.Collections.Generic;

namespace Infrastructure.DatabaseDbFirst.Entities;

public partial class GameEntity
{
    public long GameId { get; set; }

    public DateTime StartTime { get; set; }

    public string GameMode { get; set; } = null!;

    public virtual ICollection<Piece> Pieces { get; set; } = new List<Piece>();

    public virtual ICollection<Player> Players { get; set; } = new List<Player>();
}
