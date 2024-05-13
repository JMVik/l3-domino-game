namespace Infrastructure.Database.Entities;

public class PlayerEntity
{
    public long GameId { get; set; }

    public long PlayerId { get; set; }

    public long UserId { get; set; }

    public DateTime EndTime { get; set; }

    public int Status { get; set; }

    public int Points { get; set; }

    public virtual GameEntity Game { get; set; } = null!;

    public virtual UserEntity User { get; set; } = null!;
}
