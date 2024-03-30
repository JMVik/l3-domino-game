using DominoCommon.com.domino.common.Scripts;

namespace Application.Interfaces;

public interface ILobbyManager
{
    void CreateLobby(IClient creator, int maxNumberOfPlayer);
    void AddPlayerToLobby(IClient player, int lobbyId);
    void RemovePlayerFromLobby(IClient player, int lobbyId);
    void ReadyPlayerStateChange(IClient player, int lobbyId);
    Lobby? GetLobbyForClient(IClient client);
    Lobby? GetLobbyById(int lobbyId);
    List<Lobby> GetAllLobbies();
    bool PlayerHasAlreadyALobby(IClient player);
    bool PlayerIsAlreadyInALobby(IClient player);
    bool PlayerIsInLobby(IClient player, int lobbyId);
    bool MaxNumberOfPlayerReached(int lobbyId);
    int GetTimerOfLobby(int lobbyId);
}
