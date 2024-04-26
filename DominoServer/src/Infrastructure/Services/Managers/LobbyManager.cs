using Application.Interfaces;
using Application.Interfaces.Managers;
using DominoCommon.com.domino.common.Scripts.Domain;
using Timer = DominoCommon.com.domino.common.Scripts.Domain.Timer;

namespace Infrastructure.Services.Managers;

public class LobbyManager(ITimerManager timerManager) : ILobbyManager
{
    private int lobbyIdCounter = 1;
    private readonly List<Lobby> lobbies = [];

    public void CreateLobby(IClient creator, int maxNumberOfPlayer)
    {
        LobbyPlayer lobbyCreator = new(creator.Id, creator.User!.Login);
        lobbies.Add(new Lobby
        {
            Id = lobbyIdCounter++,
            Creator = lobbyCreator,
            MaxNumberOfPlayer = maxNumberOfPlayer,
            PlayersInLobby = [lobbyCreator]
        });
    }

    public void AddPlayerToLobby(IClient player, int lobbyId)
    {
        Lobby lobby = lobbies.First(l => l.Id == lobbyId);
        lobby.PlayersInLobby.Add(new LobbyPlayer(player.Id, player.User!.Login));
    }

    public void RemovePlayerFromLobby(IClient player, int lobbyId)
    {
        Lobby lobby = lobbies.First(l => l.Id == lobbyId);
        lobby.PlayersInLobby.Remove(lobby.PlayersInLobby.First(p => p.ClientId == player.Id));
        if (lobby.IsEmpty())
        {
            lobbies.Remove(lobby);
        }
    }

    public void ReadyPlayerStateChange(IClient player, int lobbyId)
    {
        Lobby lobby = lobbies.First(l => l.Id == lobbyId);
        LobbyPlayer lobbyPlayer = lobby.PlayersInLobby.First(p => p.ClientId == player.Id);
        lobbyPlayer.IsReady = !lobbyPlayer.IsReady;
        timerManager.UpdateTimerInLobby(lobby);
    }

    public Lobby? GetLobbyForClient(IClient client)
    {
        return lobbies.FirstOrDefault(l => l.PlayersInLobby.Any(p => p.ClientId == client.Id));
    }

    public Lobby? GetLobbyById(int lobbyId)
    {
        return lobbies.FirstOrDefault(l => l.Id.Equals(lobbyId));
    }

    public List<Lobby> GetAllLobbies()
    {
        return [..lobbies];
    }

    public List<Lobby> GetLobbiesWithTimerStarted()
    {
        return lobbies.Where(l => l.Timer.HasStarted).ToList();
    }

    public bool PlayerHasAlreadyALobby(IClient player)
    {
        return lobbies.Any(l => l.Creator.ClientId == player.Id);
    }

    public bool PlayerIsAlreadyInALobby(IClient player)
    {
        return lobbies.Any(l => l.PlayersInLobby.Any(p => p.ClientId == player.Id));
    }

    public bool PlayerIsInLobby(IClient player, int lobbyId)
    {
        return lobbies.First(l => l.Id == lobbyId).PlayersInLobby.Any(p => p.ClientId == player.Id);
    }

    public bool MaxNumberOfPlayerReached(int lobbyId)
    {
        Lobby lobby = lobbies.First(l => l.Id == lobbyId);
        return lobby.PlayersInLobby.Count == lobby.MaxNumberOfPlayer;
    }

    public Timer GetTimerOfLobby(int lobbyId)
    {
        return lobbies.First(l => l.Id == lobbyId).Timer;
    }

    public void UpdateTimerInLobby(long lobbyId, int newDuration)
    {
        lobbies.First(l => l.Id == lobbyId).Timer.Duration = newDuration;
    }
}
