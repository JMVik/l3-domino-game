using Application.Common;
using Application.Exceptions.Player;
using Application.Interfaces;

using MediatR;

namespace Application.Messages.Commands.Lobby;

using Application.Interfaces.Managers;
using DominoCommon.com.domino.common.Scripts.Domain;

public class LeaveLobbyCommand : ICommand
{
    public required IClient LeavingPlayer { get; set; }
}

public class LeaveLobbyCommandHandler(ILobbyManager lobbyManager) : ICommandHandler<LeaveLobbyCommand, Unit>
{
    public async Task<Unit> Handle(LeaveLobbyCommand request, CancellationToken cancellationToken)
    {
        Lobby lobby = lobbyManager.GetLobbyForClient(request.LeavingPlayer) ?? throw new PlayerNotInALobbyException("User is not in a lobby");
        
        lobbyManager.RemovePlayerFromLobby(request.LeavingPlayer, lobby.Id);

        await Task.CompletedTask;

        return Unit.Value;
    }
}