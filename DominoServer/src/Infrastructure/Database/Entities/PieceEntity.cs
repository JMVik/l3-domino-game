namespace Infrastructure.Database.Entities;

public class PieceEntity
{
    public long GameId { get; set; }

    public long PlayerId { get; set; }

    public long PieceId { get; set; }

    public long DomId { get; set; }

    public virtual DominoEntity Dom { get; set; } = null!;

    public virtual GameEntity Game { get; set; } = null!;
}
