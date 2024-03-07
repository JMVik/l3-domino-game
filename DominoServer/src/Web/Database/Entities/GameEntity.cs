using Web.Database.Entities.JoinEntities;

namespace Web.Database.Entities;

public class GameEntity
{
    public long Id { get; set; }

    public ICollection<UserEntity> Users { get; set; }

    public virtual List<UserGameEntity> UserGames { get; set; }
}
