namespace Infrastructure.Database.Entities;

public class ReplayEntity
{
    public long ReplayId { get; set; }

    public int Order { get; set; }

    public virtual GameEntity Game { get; set; } = null!;
}
