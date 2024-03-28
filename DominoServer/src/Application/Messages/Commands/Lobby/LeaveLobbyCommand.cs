using Application.Common;
using Application.Exceptions;
using Application.Interfaces;

using MediatR;

namespace Application.Messages.Commands.Lobby;

using DominoCommon.com.domino.common.Scripts;

public class LeaveLobbyCommand : ICommand
{
    public required LobbyPlayer LeavingPlayer { get; set; }
    public required int LobbyIdToLeave { get; set; }
}

public class LeaveLobbyCommandHandler(ILobbyManager lobbyManager) : ICommandHandler<LeaveLobbyCommand, Unit>
{
    public async Task<Unit> Handle(LeaveLobbyCommand request, CancellationToken cancellationToken)
    {
        if (!lobbyManager.PlayerIsAlreadyInALobby(request.LeavingPlayer))
        {
            throw new PlayerNotInALobbyException("User is not in a lobby");
        }

        if (lobbyManager.GetLobbyById(request.LobbyIdToLeave) is null)
        {
            throw new LobbyNotExistingException("Lobby do not exist");
        }

        lobbyManager.RemovePlayerFromLobby(request.LeavingPlayer, request.LobbyIdToLeave);

        await Task.CompletedTask;

        return Unit.Value;
    }
}