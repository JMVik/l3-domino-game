using Application.Interfaces;
using Application.Interfaces.Managers;

using Domain;
using Domain.Game;

using Timer = Domain.Timer;

namespace Infrastructure.Services.Managers;

public class GameManager : IGameManager
{
    private readonly List<Game> games = [];

    public Game GetById(int gameId)
    {
        lock (games)
        {
            return games.First(g => g.Id == gameId);
        }
    }

    public void CreateGameFromLobby(Lobby lobby, int seed)
    {
        List<GamePlayer> players = lobby.PlayersInLobby.Select(lobbyPlayer => new GamePlayer(lobbyPlayer)).ToList();
        lock (games)
        {
            games.Add(new Game(lobby.Id, players, seed));
        }
    }

    public Game? GetForClient(IClient client)
    {
        lock (games)
        {
            return games.FirstOrDefault(g => g.Players.Any(p => p.Id == client.User!.Id));
        }
    }

    public bool AllPlayersReadyForGame(int gameId)
    {
        lock (games)
        {
            Game game = games.First(g => g.Id == gameId);
            return game.Players.All(gp => gp.IsReady);
        }
    }

    public void StartTimerForGame(int gameId)
    {
        lock (games)
        {
            Game game = games.First(g => g.Id == gameId);
            game.StartTimer.HasStarted = true;
            game.StartTimer.Duration = IGameManager.GameTimerStarting;
        }
    }

    public Timer GetStartTimerForGame(int gameId)
    {
        lock (games)
        {
            return games.First(g => g.Id == gameId).StartTimer;
        }
    }

    public List<Game> GetGamesWithTimerStarted()
    {
        lock (games)
        {
            return games.Where(g => g.StartTimer.HasStarted).ToList();
        }
    }

    public void UpdateStartTimer(int gameId, int newDuration)
    {
        lock (games)
        {
            games.First(g => g.Id == gameId).StartTimer.Duration = newDuration;
        }
    }
}
