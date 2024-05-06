using System;
using System.Collections.Generic;

namespace Infrastructure.DatabaseDbFirst.Entities;

public partial class Piece
{
    public int GameId { get; set; }

    public int PlayerId { get; set; }

    public int PieceId { get; set; }

    public int DomId { get; set; }

    public virtual Domino Dom { get; set; } = null!;

    public virtual GameEntity Game { get; set; } = null!;
}
