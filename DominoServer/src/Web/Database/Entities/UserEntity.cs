using Web.Database.Entities.JoinEntities;

namespace Web.Database.Entities;

public class UserEntity
{
    public long Id { get; set; }
    public required string Login { get; set; }
    public required string Password { get; set; }

    public UserEntity()
    {
        Games = new HashSet<GameEntity>();
    }

    public ICollection<GameEntity> Games { get; set; }

    public virtual List<UserGameEntity> UserGames { get; set; }
}
