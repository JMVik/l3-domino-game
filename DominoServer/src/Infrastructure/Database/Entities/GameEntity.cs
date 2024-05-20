using DominoCommon.com.domino.common.Scripts.Enums;

namespace Infrastructure.Database.Entities;

public class GameEntity
{
    public long Id { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public GameMode GameMode { get; set; }

    public int Bet { get; set; }

    public long WinnerId { get; set; }

    public int GameDuration { get; set; }

    public int TurnDuration { get; set; }

    public virtual ICollection<MoveEntity> Moves { get; set; } = [];

    public virtual ICollection<UserEntity> Users { get; set; } = [];

    public virtual ICollection<UserGameEntity> UserGames { get; set; } = [];

    public virtual ICollection<GameTournamentEntity> GameTournaments { get; set; } = [];
}
