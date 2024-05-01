using Application.Common;
using Application.Exceptions.Lobby;
using Application.Exceptions.Player;
using Application.Interfaces;
using Application.Interfaces.Managers;

using MediatR;

namespace Application.Messages.Commands.Lobby;

public class JoinLobbyCommand(IClient joiningPlayer, int lobbyIdToJoin) : ICommand
{
    public IClient JoiningPlayer { get; set; } = joiningPlayer;
    public int LobbyIdToJoin { get; set; } = lobbyIdToJoin;
}

public class JoinLobbyCommandHandler(ILobbyManager lobbyManager) : ICommandHandler<JoinLobbyCommand, Unit>
{
    public Task<Unit> Handle(JoinLobbyCommand request, CancellationToken cancellationToken)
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

        return Task.FromResult(Unit.Value);
    }
}