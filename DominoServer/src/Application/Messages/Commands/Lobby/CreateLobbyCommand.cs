using Application.Common;
using Application.Exceptions.Player;
using Application.Interfaces;
using Application.Interfaces.Managers;
using MediatR;

namespace Application.Messages.Commands.Lobby;

public class CreateLobbyCommand : ICommand
{
    public required IClient Creator { get; set; }
    public required int MaxNumberOfPlayer { get; set; }
}

public class CreateLobbyCommandHandler(ILobbyManager lobbyManager) : ICommandHandler<CreateLobbyCommand, Unit>
{
    public async Task<Unit> Handle(CreateLobbyCommand request, CancellationToken cancellationToken)
    {
        if (lobbyManager.PlayerHasAlreadyALobby(request.Creator))
        {
            throw new PlayerAlreadyCreatedALobbyException("Player already created a lobby");
        }

        lobbyManager.CreateLobby(request.Creator, request.MaxNumberOfPlayer);

        await Task.CompletedTask;

        return Unit.Value;
    }
}