using Application.Interfaces;
using Application.Interfaces.Managers;

using Domain;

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

    public void CreateGameFromLobby(Lobby lobby)
    {
        lock (games)
        {
            games.Add(new Game
            {
                Id = lobby.Id,
                Players = [.. lobby.PlayersInLobby.Select(lobbyPlayer => new GamePlayer(lobbyPlayer))]
            });
        }
    }

    public Game? GetForClient(IClient client)
    {
        lock (games)
        {
            return games.FirstOrDefault(g => g.Players.Any(p => p.Id == client.User!.Id));
        }
    }
}
