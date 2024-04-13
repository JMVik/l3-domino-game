using DominoCommon.com.domino.common.Scripts;

using Infrastructure.Database.Entities.JoinEntities;

namespace Infrastructure.Database.Entities;

public class UserEntity
{
    public long Id { get; set; }
    public required string Email { get; set; }
    public required string Password { get; set; }
    public required string Login { get; set; }

    public UserEntity()
    {
        Games = new HashSet<GameEntity>();
    }

    public ICollection<GameEntity> Games { get; set; }

    public virtual List<UserGameEntity> UserGames { get; set; }

    public User ToDomainEntity()
    {
        return new User
        {
            Email = Email,
            Login = Login
        };
    }
}
