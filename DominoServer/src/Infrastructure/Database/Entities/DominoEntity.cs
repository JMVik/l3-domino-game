namespace Infrastructure.Database.Entities;

public class DominoEntity
{
    public long DomId { get; set; }

    public string DomType { get; set; } = null!;

    public virtual ICollection<PieceEntity> Pieces { get; set; } = new List<PieceEntity>();
}
