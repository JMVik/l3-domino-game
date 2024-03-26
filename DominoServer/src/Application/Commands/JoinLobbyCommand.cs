using Application.Common;
using Application.Exceptions;
using Application.Interfaces;
using DominoCommon.com.domino.common.Scripts;

using MediatR;

namespace Application.Commands;

public class JoinLobbyCommand : ICommand
{
    public required LobbyPlayer JoiningPlayer { get; set; }
    public required Lobby LobbyToJoin { get; set; }
}

public class JoinLobbyCommandHandler(ILobbyManager lobbyManager) : ICommandHandler<JoinLobbyCommand, Unit>
{
    public async Task<Unit> Handle(JoinLobbyCommand request, CancellationToken cancellationToken)
    {
        if (lobbyManager.PlayerIsAlreadyInALobby(request.JoiningPlayer))
        {
            throw new PlayerAlreadyInALobbyException("User is already in a lobby");
        }
        if (lobbyManager.MaxNumberOfPlayerReached(request.JoiningPlayer, request.LobbyToJoin))
        {
            throw new MaxNumberOfPlayerReachedException("The limit of player in the lobby has been reached");
        }

        lobbyManager.AddPlayerToLobby(request.JoiningPlayer, request.LobbyToJoin);

        await Task.CompletedTask;

        return Unit.Value;
    }
}