using System;
using System.Collections.Generic;

namespace Infrastructure.DatabaseDbFirst.Entities;

public partial class Domino
{
    public long DomId { get; set; }

    public string DomType { get; set; } = null!;

    public virtual ICollection<Piece> Pieces { get; set; } = new List<Piece>();
}
