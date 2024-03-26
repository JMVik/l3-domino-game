using Application.Interfaces;
using DominoCommon.com.domino.common.Scripts;

namespace Infrastructure.Services;

public class LobbyManager : ILobbyManager
{
    private readonly List<Lobby> lobbyList = [];

    public void CreateLobby(LobbyPlayer creator, int maxNumberOfPlayer)
    {
        lobbyList.Add(new Lobby
        {
            Creator = creator,
            MaxNumberOfPlayer = maxNumberOfPlayer,
            PlayersInLobby = [creator]
        });
    }

    public void AddPlayerToLobby(LobbyPlayer player, Lobby lobbyToJoin)
    {
        lobbyToJoin.PlayersInLobby.Add(player);
    }

    public void Remove(Lobby lobby)
    {
        lobbyList.Remove(lobby);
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

    public bool MaxNumberOfPlayerReached(LobbyPlayer joiningPlayer, Lobby lobbyToJoin)
    {
        return lobbyToJoin.PlayersInLobby.Count == lobbyToJoin.MaxNumberOfPlayer;
    }
}
