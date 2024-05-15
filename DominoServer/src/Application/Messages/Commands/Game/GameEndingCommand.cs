using Application.Common;
using Application.Interfaces.Managers;

namespace Application.Messages.Commands.Game;

using Domain.Game;

public class GameEndingCommand(int gameId) : ICommand<Game>
{
    public int GameId { get; set; } = gameId;
}

public class GameEndingCommandHandler(IGameManager gameManager) : ICommandHandler<GameEndingCommand, Game>
{
    public Task<Game> Handle(GameEndingCommand request, CancellationToken cancellationToken)
    {
        Game game = gameManager.GetById(request.GameId);
        game.GeneralTimer.HasStarted = false;
        game.PlayerTurnTimer.HasStarted = false;
        return Task.FromResult(game);
    }
}
