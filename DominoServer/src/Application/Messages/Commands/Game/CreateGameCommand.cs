using Application.Common;
using Application.Exceptions.Lobby;
using Application.Interfaces.Managers;

using MediatR;

namespace Application.Messages.Commands.Game;

using DominoCommon.com.domino.common.Scripts.Domain;

public class CreateGameCommand : ICommand
{
    public required int LobbyId { get; set; }
}

public class CreateGameCommandHandler(IGameManager gameManager, ILobbyManager lobbyManager) : ICommandHandler<CreateGameCommand, Unit>
{
    public Task<Unit> Handle(CreateGameCommand request, CancellationToken cancellationToken)
    {
        Lobby lobby = lobbyManager.GetLobbyById(request.LobbyId) ?? throw new LobbyNotExistingException("Lobby not found");
        gameManager.CreateGameFromLobby(lobby);
        return Task.FromResult(Unit.Value);
    }
}