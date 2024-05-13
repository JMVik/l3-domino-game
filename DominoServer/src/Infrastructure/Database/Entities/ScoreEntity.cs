namespace Infrastructure.Database.Entities;

public class ScoreEntity
{
    public long UserId { get; set; }

    public int PointsTotal { get; set; }

    public long RankId { get; set; }

    public virtual RankEntity Rank { get; set; } = null!;

    public virtual UserEntity User { get; set; } = null!;
}
