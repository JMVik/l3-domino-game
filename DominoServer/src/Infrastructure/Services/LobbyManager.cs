using Application.Interfaces;

using DominoCommon.com.domino.common.Scripts;

namespace Infrastructure.Services;

public class LobbyManager : ILobbyManager
{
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

    public Lobby? GetLobbyForClient(IClient client)
    {
        return lobbyList.FirstOrDefault(l => l.Creator.Id.Equals(client.Id));
    }

    public bool PlayerHasAlreadyALobby(LobbyPlayer player)
    {
        return lobbyList.Any(l => l.Creator.Equals(player));
    }

    public bool PlayerIsAlreadyInALobby(LobbyPlayer joiningPlayer)
    {
        return lobbyList.Any(l => l.PlayersInLobby.Contains(joiningPlayer));
    }

    public bool MaxNumberOfPlayerReached(LobbyPlayer joiningPlayer, int lobbyId)
    {
        Lobby lobby = lobbyList.First(l => l.Id == lobbyId);
        return lobby.PlayersInLobby.Count == lobby.MaxNumberOfPlayer;
    }
}
