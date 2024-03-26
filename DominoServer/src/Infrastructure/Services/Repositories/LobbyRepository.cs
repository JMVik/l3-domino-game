using Application.Exceptions;
using Application.Interfaces.Repositories;
using DominoCommon.com.domino.common.Scripts;

namespace Infrastructure.Services.Repositories;

public class LobbyRepository : ILobbyRepository
{
    private readonly Dictionary<long, Lobby> lobbies = [];

    public async Task<Lobby> Create(Lobby lobby)
    {
        if (!lobbies.TryAdd(lobby.CreatorId, lobby))
        {
            throw new UserAlreadyCreatedALobby("User already created a lobby");
        }
        return lobby;
    }

    public Task<List<Lobby>> GetLobbies()
    {
        return Task.FromResult(lobbies.Values.ToList());
    }

    public async Task<bool> UserHasAlreadyCreateALobby(long creatorId)
    {
        return lobbies.ContainsKey(creatorId);
    }
}
