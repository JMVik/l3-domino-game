namespace Infrastructure.Database.Entities;

public class GameModeEntity
{
    public int GameModeId { get; set; }

    public string Name { get; set; }

    public virtual ICollection<GameEntity> Games { get; set; } = [];

    public string ToDomainEntity()
    {
        return Name;
    }
}
