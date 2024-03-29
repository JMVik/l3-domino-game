using Application.Common;
using Application.Exceptions;
using Application.Interfaces;
using DominoCommon.com.domino.common.Scripts;
using MediatR;

namespace Application.Messages.Commands.Lobby;

public class ReadyStateChangeCommand : ICommand
{
    public required LobbyPlayer ReadyStateChangePlayer { get; set; }
    public required int LobbyId { get; set; }
}

public class ReadyStateChangeCommandHandler(ILobbyManager lobbyManager) : ICommandHandler<ReadyStateChangeCommand, Unit>
{
    public async Task<Unit> Handle(ReadyStateChangeCommand request, CancellationToken cancellationToken)
    {
        if (lobbyManager.GetLobbyById(request.LobbyId) is null)
        {
            throw new LobbyNotExistingException("Lobby do not exist");
        }

        if (!lobbyManager.GetLobbyById(request.LobbyId)!.PlayersInLobby.Contains(request.ReadyStateChangePlayer))
        {
            throw new PlayerNotInTheLobbyException("Player is not in this lobby");
        }

        lobbyManager.ReadyPlayerStateChange(request.ReadyStateChangePlayer, request.LobbyId);

        await Task.CompletedTask;

        return Unit.Value;
    }
}