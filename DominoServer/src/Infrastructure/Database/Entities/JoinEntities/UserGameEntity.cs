namespace Infrastructure.Database.Entities.JoinEntities;

public class UserGameEntity
{
    public long UserId { get; set; }
    public long GameId { get; set; }

    public virtual UserEntity User { get; set; }
    public virtual GameEntity Game { get; set; }
}
