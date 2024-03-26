using DominoCommon.com.domino.common.Scripts;

namespace Application.Interfaces;

public interface ILobbyManager
{
    void CreateLobby(LobbyPlayer creator, int maxNumberOfPlayer);
    void Remove(Lobby lobby);
    Lobby? GetLobbyForClient(IClient client);
    bool PlayerHasAlreadyALobby(LobbyPlayer player);
}

