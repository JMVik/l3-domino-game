namespace Infrastructure.Database.Entities;

public class RankEntity
{
    public long RankId { get; set; }

    public string RankName { get; set; } = null!;

    public int MinPoints { get; set; }

    public virtual ICollection<ScoreEntity> Scores { get; set; } = new List<ScoreEntity>();
}
