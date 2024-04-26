using Application.Common;
using Application.Exceptions.Lobby;
using Application.Exceptions.Player;
using Application.Interfaces;
using Application.Interfaces.Managers;
using MediatR;

namespace Application.Messages.Commands.Lobby;

public class JoinLobbyCommand : ICommand
{
    public required IClient JoiningPlayer { get; set; }
    public required int LobbyIdToJoin { get; set; }
}

public class JoinLobbyCommandHandler(ILobbyManager lobbyManager) : ICommandHandler<JoinLobbyCommand, Unit>
{
    public async Task<Unit> Handle(JoinLobbyCommand request, CancellationToken cancellationToken)
    {
        if (lobbyManager.PlayerIsAlreadyInALobby(request.JoiningPlayer))
        {
            throw new PlayerAlreadyInALobbyException("User is already in a lobby");
        }

        if (lobbyManager.MaxNumberOfPlayerReached(request.LobbyIdToJoin))
        {
            throw new MaxNumberOfPlayerReachedException("The limit of player in the lobby has been reached");
        }

        lobbyManager.AddPlayerToLobby(request.JoiningPlayer, request.LobbyIdToJoin);

        await Task.CompletedTask;

        return Unit.Value;
    }
}