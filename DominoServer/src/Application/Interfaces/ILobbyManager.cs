using DominoCommon.com.domino.common.Scripts;

namespace Application.Interfaces;

public interface ILobbyManager
{
    Lobby? GetLobbyForClient(IClient client);
    void CreateLobby(LobbyPlayer creator, int maxNumberOfPlayer);
    void AddPlayerToLobby(LobbyPlayer player, int lobbyId);
    bool PlayerHasAlreadyALobby(LobbyPlayer player);
    bool PlayerIsAlreadyInALobby(LobbyPlayer joiningPlayer);
    bool MaxNumberOfPlayerReached(LobbyPlayer joiningPlayer, int lobbyId);
}
