using DominoCommon.com.domino.common.Scripts;

namespace Application.Interfaces;

public interface ILobbyManager
{
    void CreateLobby(LobbyPlayer creator, int maxNumberOfPlayer);
    void AddPlayerToLobby(LobbyPlayer player, Lobby lobbyToJoin);
    void Remove(Lobby lobby);
    Lobby? GetLobbyForClient(IClient client);
    bool PlayerHasAlreadyALobby(LobbyPlayer player);
    bool PlayerIsAlreadyInALobby(LobbyPlayer joiningPlayer);
    bool MaxNumberOfPlayerReached(LobbyPlayer joiningPlayer, Lobby lobbyToJoin);
}

