using Application.Common;
using Application.Interfaces.Managers;

namespace Application.Messages.Commands.Game;

using Domain.Game;

public class GameStartingCommand(int gameId) : ICommand<Game>
{
    public int GameId { get; set; } = gameId;
}

public class GameStartingCommandHandler(IGameManager gameManager) : ICommandHandler<GameStartingCommand, Game>
{
    public Task<Game> Handle(GameStartingCommand request, CancellationToken cancellationToken)
    {
        Game game = gameManager.GetById(request.GameId);
        game.DistributeDominoes();
        game.StartTimer.HasStarted = false;
        return Task.FromResult(game);
    }
}
