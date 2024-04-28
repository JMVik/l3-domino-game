using Domain;

namespace Application.Interfaces.Managers;

public interface IGameManager
{
    public const int GameTimerStarting = 5;

    Game GetById(int gameId);
    void CreateGameFromLobby(Lobby lobby);
    Game? GetForClient(IClient client);
}
