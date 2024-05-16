namespace Infrastructure.Database.Entities;

public class MoveEntity
{
    public long MoveId { get; set; }

    public int Row { get; set; }

    public int Col { get; set; }

    public string Orientation { get; set; }

    public long ReplayId { get; set; }

    public long UserId { get; set; }

    public virtual ICollection<DominoEntity> Dominos { get; set; } = [];

    public virtual ReplayEntity Replay { get; set; } = null!;

    public virtual UserEntity User { get; set; } = null!;
}
