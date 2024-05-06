using System;
using System.Collections.Generic;

namespace Infrastructure.DatabaseDbFirst.Entities;

public partial class Piece
{
    public long GameId { get; set; }

    public long PlayerId { get; set; }

    public long PieceId { get; set; }

    public long DomId { get; set; }

    public virtual Domino Dom { get; set; } = null!;

    public virtual GameEntity Game { get; set; } = null!;
}
