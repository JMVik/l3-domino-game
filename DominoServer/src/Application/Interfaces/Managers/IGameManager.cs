using Domain;
using Domain.Game;

using Timer = Domain.Timer;

namespace Application.Interfaces.Managers;

public interface IGameManager
{
    public const int GameTimerStarting = 5;

    Game GetById(int gameId);
    void CreateGameFromLobby(Lobby lobby, int seed);
    Game? GetForClient(IClient client);
    bool AllPlayersReadyForGame(int gameId);
    void StartTimerForGame(int gameId);
    Timer GetStartTimerForGame(int gameId);
    List<Game> GetGamesWithTimerStarted();
    void UpdateStartTimer(int gameId, int newDuration);
}
