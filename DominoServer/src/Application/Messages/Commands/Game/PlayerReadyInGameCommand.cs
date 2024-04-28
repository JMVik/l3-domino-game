using Application.Common;
using Application.Exceptions;
using Application.Interfaces;
using Application.Interfaces.Managers;

using MediatR;

namespace Application.Messages.Commands.Game;

using Domain;

public class PlayerReadyInGameCommand : ICommand<int>
{
    public required IClient Client { get; set; }
}

public class PlayerReadyInGameCommandHandler(IGameManager gameManager) : ICommandHandler<PlayerReadyInGameCommand, int>
{
    public Task<int> Handle(PlayerReadyInGameCommand request, CancellationToken cancellationToken)
    {
        Game game = gameManager.GetForClient(request.Client) ?? throw new GameNotFoundForPlayerException("Player isn't in a game");

        game.Players.First(gp => gp.Id == request.Client.User!.Id).IsReady = true;

        return Task.FromResult(game.Id);
    }
}
