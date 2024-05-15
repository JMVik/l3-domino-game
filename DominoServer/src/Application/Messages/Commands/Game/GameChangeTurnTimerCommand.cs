using Application.Common;
using Application.Interfaces.Managers;

namespace Application.Messages.Commands.Game;

using Domain.Game;

public class GameChangeTurnTimerCommand(int gameId, bool timerExpired) : ICommand<Game>
{
    public int GameId { get; set; } = gameId;
    public bool TimerExpired { get; set; } = timerExpired;
}

public class GameChangeTurnTimerCommandHandler(IGameManager gameManager) : ICommandHandler<GameChangeTurnTimerCommand, Game>
{
    public Task<Game> Handle(GameChangeTurnTimerCommand request, CancellationToken cancellationToken)
    {
        Game game = gameManager.GetById(request.GameId);
        game.StartTimer.HasStarted = false;
        game.PlayerTurnTimer.Duration = IGameManager.GameTimerPerPlayer;
        if (request.TimerExpired) game.NextTurn();
        return Task.FromResult(game);
    }
}
