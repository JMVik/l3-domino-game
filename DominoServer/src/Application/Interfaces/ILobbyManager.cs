using DominoCommon.com.domino.common.Scripts;

namespace Application.Interfaces;

public interface ILobbyManager
{
    void CreateLobby(LobbyPlayer creator, int maxNumberOfPlayer);
    void AddPlayerToLobby(LobbyPlayer player, int lobbyId);
    void RemovePlayerFromLobby(LobbyPlayer player, int lobbyId);
    void ReadyPlayerStateChange(LobbyPlayer player, int lobbyId);
    Lobby? GetLobbyForClient(IClient client);
    Lobby? GetLobbyById(int lobbyId);
    List<Lobby> GetAllLobbies();
    bool PlayerHasAlreadyALobby(LobbyPlayer player);
    bool PlayerIsAlreadyInALobby(LobbyPlayer joiningPlayer);
    bool MaxNumberOfPlayerReached(int lobbyId);
    int NumberOfPlayerReady(Lobby lobby);
    int GetTimerOfLobby(int lobbyId);
    List<IClient> GetAllClientForLobby(int lobbyId);
}
