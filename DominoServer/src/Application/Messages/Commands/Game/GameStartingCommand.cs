using Application.Common;
using Application.Interfaces.Managers;

namespace Application.Messages.Commands.Game;

using Domain.Game;

public class GameStartingCommand : ICommand<Game>
{
    public required int GameId { get; set; }
}

public class GameStartingCommandHandler(IGameManager gameManager) : ICommandHandler<GameStartingCommand, Game>
{
    public Task<Game> Handle(GameStartingCommand request, CancellationToken cancellationToken)
    {
        Game game = gameManager.GetById(request.GameId);
        game.DistributeDominoes();
        return Task.FromResult(game);
    }
}
