using Application.Interfaces;

using DominoCommon.com.domino.common.Scripts;
using DominoCommon.com.domino.common.Scripts.Networking;

namespace Infrastructure.Services;

public class LobbyManager : ILobbyManager
{
    private const int OneMinute = 60;
    private int lobbyIdCounter = 1;
    private readonly List<Lobby> lobbyList = [];

    public void CreateLobby(LobbyPlayer creator, int maxNumberOfPlayer)
    {
        lobbyList.Add(new Lobby
        {
            Id = lobbyIdCounter++,
            Creator = creator,
            MaxNumberOfPlayer = maxNumberOfPlayer,
            PlayersInLobby = [creator]
        });
    }

    public void AddPlayerToLobby(LobbyPlayer player, int lobbyId)
    {
        lobbyList.First(l => l.Id == lobbyId).PlayersInLobby.Add(player);
    }

    public void RemovePlayerFromLobby(LobbyPlayer player, int lobbyId)
    {
        Lobby lobby = lobbyList.First(l => l.Id == lobbyId);
        lobby.PlayersInLobby.Remove(player);
        if (lobby.PlayersInLobby.Count == 0)
        {
            lobbyList.Remove(lobby);
        }
    }

    public void ReadyPlayerStateChange(LobbyPlayer player, int lobbyId)
    {
        Lobby lobby = lobbyList.First(l => l.Id == lobbyId);
        LobbyPlayer lobbyPlayer = lobby.PlayersInLobby.First(p => p.Equals(player));
        lobbyPlayer.IsReady = !lobbyPlayer.IsReady;
        if (NumberOfPlayerReady(lobby) > 0)
        {
            lobby.Timer = OneMinute;
        }
        else
        {
            lobby.Timer = -1;
        }
    }

    public Lobby? GetLobbyForClient(IClient client)
    {
        return lobbyList.FirstOrDefault(l => l.Creator.ClientId.Equals(client.Id));
    }

    public Lobby? GetLobbyById(int lobbyId)
    {
        return lobbyList.FirstOrDefault(l => l.Id.Equals(lobbyId));
    }

    public List<Lobby> GetAllLobbies()
    {
        return new List<Lobby>(lobbyList);
    }

    public bool PlayerHasAlreadyALobby(LobbyPlayer player)
    {
        return lobbyList.Any(l => l.Creator.Equals(player));
    }

    public bool PlayerIsAlreadyInALobby(LobbyPlayer joiningPlayer)
    {
        return lobbyList.Any(l => l.PlayersInLobby.Contains(joiningPlayer));
    }

    public bool MaxNumberOfPlayerReached(int lobbyId)
    {
        Lobby lobby = lobbyList.First(l => l.Id == lobbyId);
        return lobby.PlayersInLobby.Count == lobby.MaxNumberOfPlayer;
    }

    public int NumberOfPlayerReady(Lobby lobby)
    {
        return lobby.PlayersInLobby.Count(l => l.IsReady);
    }

    public int GetTimerOfLobby(int lobbyId)
    {
        return lobbyList.First(l => l.Id == lobbyId).Timer;
    }

    public List<IClient> GetAllClientForLobby(int lobbyId)
    {
        throw new NotImplementedException();
    }
}
