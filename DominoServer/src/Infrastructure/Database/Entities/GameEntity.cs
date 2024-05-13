namespace Infrastructure.Database.Entities;

public class GameEntity
{
    public long GameId { get; set; }

    public DateTime StartTime { get; set; }

    public string GameMode { get; set; } = null!;

    public virtual ICollection<PieceEntity> Pieces { get; set; } = new List<PieceEntity>();

    public virtual ICollection<PlayerEntity> Players { get; set; } = new List<PlayerEntity>();
}
