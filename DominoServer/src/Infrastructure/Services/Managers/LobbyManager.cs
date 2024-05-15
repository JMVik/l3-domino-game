using Application.Interfaces;
using Application.Interfaces.Managers;

using Domain;

namespace Infrastructure.Services.Managers;

public class LobbyManager(ITimerManager timerManager) : ILobbyManager
{
    private int lobbyIdCounter = 1;
    private readonly List<Lobby> lobbies = [];

    public Lobby CreateLobby(IClient creator, int maxNumberOfPlayer, bool lobbyPublic, string name, bool ranked)
    {
        lock (lobbies)
        {
            LobbyPlayer lobbyCreator = new(creator.User!);
            Lobby newLobby = new(lobbyIdCounter++, lobbyCreator, maxNumberOfPlayer, lobbyPublic, name, ranked)
            {
                PlayersInLobby = [lobbyCreator]
            };
            lobbies.Add(newLobby);
            return newLobby;
        }
    }

    public void AddPlayerToLobby(IClient player, int lobbyId)
    {
        lock (lobbies)
        {
            Lobby lobby = lobbies.First(l => l.Id == lobbyId);
            lobby.PlayersInLobby.Add(new LobbyPlayer(player.User!));
            timerManager.UpdateTimerInLobby(lobby);
        }
    }

    public void RemovePlayerFromLobby(IClient player, int lobbyId)
    {
        lock (lobbies)
        {
            Lobby lobby = lobbies.First(l => l.Id == lobbyId);
            lobby.PlayersInLobby.Remove(lobby.PlayersInLobby.First(p => p.Id == player.User!.Id));
            if (lobby.IsEmpty())
            {
                lobbies.Remove(lobby);
            }
            else
            {
                lobby.Creator = lobby.PlayersInLobby[0];
            }
        }
    }

    public void ReadyPlayerStateChange(IClient player, int lobbyId)
    {
        lock (lobbies)
        {
            Lobby lobby = lobbies.First(l => l.Id == lobbyId);
            LobbyPlayer lobbyPlayer = lobby.PlayersInLobby.First(p => p.Id == player.User!.Id);
            lobbyPlayer.IsReady = !lobbyPlayer.IsReady;
            timerManager.UpdateTimerInLobby(lobby);
        }
    }

    public Lobby? GetLobbyForClient(IClient client)
    {
        lock (lobbies)
        {
            return lobbies.FirstOrDefault(l => l.PlayersInLobby.Any(p => p.Id == client.User!.Id));
        }
    }

    public Lobby? GetLobbyById(int lobbyId)
    {
        lock (lobbies)
        {
            return lobbies.FirstOrDefault(l => l.Id.Equals(lobbyId));
        }
    }

    public Lobby? GetARankedLobby()
    {
        lock (lobbies)
        {
            return lobbies.FirstOrDefault(l => !l.IsFull());
        }
    }

    public List<Lobby> GetAllPublicLobbies()
    {
        lock (lobbies)
        {
            return [.. lobbies.Where(l => l.IsPublic)];
        }
    }

    public List<Lobby> GetLobbiesWithTimerStarted()
    {
        lock (lobbies)
        {
            return lobbies.Where(l => l.Timer.HasStarted).ToList();
        }
    }

    public bool PlayerHasAlreadyALobby(IClient player)
    {
        lock (lobbies)
        {
            return lobbies.Any(l => l.Creator.Id == player.User!.Id);
        }
    }

    public bool PlayerIsAlreadyInALobby(IClient player)
    {
        lock (lobbies)
        {
            return lobbies.Any(l => l.PlayersInLobby.Any(p => p.Id == player.User!.Id));
        }
    }

    public bool PlayerIsInLobby(IClient player, int lobbyId)
    {
        lock (lobbies)
        {
            return lobbies.First(l => l.Id == lobbyId).PlayersInLobby.Any(p => p.Id == player.User!.Id);
        }
    }

    public bool MaxNumberOfPlayerReached(int lobbyId)
    {
        lock (lobbies)
        {
            Lobby lobby = lobbies.First(l => l.Id == lobbyId);
            return lobby.PlayersInLobby.Count == lobby.MaxNumberOfPlayer;
        }
    }

    public void UpdateTimerInLobby(int lobbyId, int newDuration)
    {
        lock (lobbies)
        {
            lobbies.First(l => l.Id == lobbyId).Timer.Duration = newDuration;
        }
    }

    public void DeleteLobby(int lobbyId)
    {
        lock (lobbies)
        {
            lobbies.Remove(lobbies.First(l => l.Id == lobbyId));
        }
    }

    public bool ExistById(int lobbyId)
    {
        lock (lobbies)
        {
            return lobbies.Any(l => l.Id == lobbyId);
        }
    }
}
