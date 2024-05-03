using System.ComponentModel.DataAnnotations.Schema;

using Domain;
using DominoCommon.com.domino.common.Scripts.Networking;
using Infrastructure.Database.Entities.JoinEntities;

namespace Infrastructure.Database.Entities;

public class UserEntity
{
    [Column("user_id")]
    public long Id { get; set; }

    [Column("email")]
    public string Email { get; set; }

    [Column("password")]
    public string Password { get; set; }

    [Column("login")]
    public string Login { get; set; }

    [Column("date_signup")]
    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public DateTime DateSignup { get; set; }

    [Column("birthday")]
    public DateTime? Birthday { get; set; }

    public UserEntity()
    {
        Games = new HashSet<GameEntity>();
    }

    public ICollection<GameEntity> Games { get; set; }

    public virtual List<UserGameEntity> UserGames { get; set; }

    public User ToDomainEntity()
    {
        return new User(Email, Login)
        {
            Id = Id
        };
    }
}
