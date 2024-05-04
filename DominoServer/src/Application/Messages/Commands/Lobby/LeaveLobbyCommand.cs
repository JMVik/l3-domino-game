using Application.Common;
using Application.Exceptions.Player;
using Application.Interfaces;

namespace Application.Messages.Commands.Lobby;

using Application.Interfaces.Managers;

using Domain;

public class LeaveLobbyCommand(IClient leavingPlayer) : ICommand<Lobby?>
{
    public IClient LeavingPlayer { get; set; } = leavingPlayer;
}

public class LeaveLobbyCommandHandler(ILobbyManager lobbyManager) : ICommandHandler<LeaveLobbyCommand, Lobby?>
{
    public Task<Lobby?> Handle(LeaveLobbyCommand request, CancellationToken cancellationToken)
    {
        Lobby lobby = lobbyManager.GetLobbyForClient(request.LeavingPlayer) ?? throw new PlayerNotInALobbyException("User is not in a lobby");
        
        lobbyManager.RemovePlayerFromLobby(request.LeavingPlayer, lobby.Id);
        
        return Task.FromResult(lobbyManager.GetLobbyById(lobby.Id));
    }
}