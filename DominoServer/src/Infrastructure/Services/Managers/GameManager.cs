using Application.Interfaces.Managers;

using DominoCommon.com.domino.common.Scripts.Domain;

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
                Players = [.. lobby.PlayersInLobby]
            });
        }
    }
}
