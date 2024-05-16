namespace Infrastructure.Database.Entities;

public class GameEntity
{
    public long GameId { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public int GameModeId { get; set; }

    public int Bet { get; set; }

    public int GameDuration { get; set; }

    public int TurnDuration { get; set; }

    public long ReplayId { get; set; }

    public virtual GameModeEntity GameMode { get; set; } = null!;

    public virtual ReplayEntity Replay { get; set; } = null!;

    public virtual ICollection<UserEntity> Users { get; set; } = [];

    public virtual ICollection<UserGameEntity> UserGames { get; set; } = [];

    public virtual ICollection<GameTournamentEntity> GameTournaments { get; set; } = [];
}
