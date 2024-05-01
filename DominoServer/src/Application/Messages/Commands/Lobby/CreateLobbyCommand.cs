using Application.Common;
using Application.Exceptions.Player;
using Application.Interfaces;
using Application.Interfaces.Managers;

using MediatR;

namespace Application.Messages.Commands.Lobby;

public class CreateLobbyCommand(IClient creator, int maxNumberOfPlayer): ICommand
{
    public IClient Creator { get; set; } = creator;
    public int MaxNumberOfPlayer { get; set; } = maxNumberOfPlayer;
}

public class CreateLobbyCommandHandler(ILobbyManager lobbyManager) : ICommandHandler<CreateLobbyCommand, Unit>
{
    public Task<Unit> Handle(CreateLobbyCommand request, CancellationToken cancellationToken)
    {
        if (lobbyManager.PlayerHasAlreadyALobby(request.Creator))
        {
            throw new PlayerAlreadyCreatedALobbyException("Player already created a lobby");
        }

        lobbyManager.CreateLobby(request.Creator, request.MaxNumberOfPlayer);

        return Task.FromResult(Unit.Value);
    }
}