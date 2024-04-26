using DominoCommon.com.domino.common.Scripts.Domain;

using Timer = DominoCommon.com.domino.common.Scripts.Domain.Timer;

namespace Application.Interfaces.Managers;

public interface ILobbyManager
{
    void CreateLobby(IClient creator, int maxNumberOfPlayer);
    void AddPlayerToLobby(IClient player, int lobbyId);
    void RemovePlayerFromLobby(IClient player, int lobbyId);
    void ReadyPlayerStateChange(IClient player, int lobbyId);
    Lobby? GetLobbyForClient(IClient client);
    Lobby? GetLobbyById(int lobbyId);
    List<Lobby> GetAllLobbies();
    List<Lobby> GetLobbiesWithTimerStarted();
    bool PlayerHasAlreadyALobby(IClient player);
    bool PlayerIsAlreadyInALobby(IClient player);
    bool PlayerIsInLobby(IClient player, int lobbyId);
    bool MaxNumberOfPlayerReached(int lobbyId);
    Timer GetTimerOfLobby(int lobbyId);
    void UpdateTimerInLobby(long lobbyId, int newDuration);
}
