using DominoCommon.com.domino.common.Scripts.Domain;

namespace Application.Interfaces.Managers;

public interface IGameManager
{
    Game GetById(int gameId);
    void CreateGameFromLobby(Lobby lobby);
}
