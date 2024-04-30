using Application.Common;
using Application.Interfaces.Managers;

namespace Application.Messages.Commands.Game;

using Domain.Game;

public class UpdateGameTimerCommand : ICommand<List<int>>
{
    public required int TimeElapsed { get; set; }
}

public class UpdateGameTimerCommandHandler(IGameManager gameManager) : ICommandHandler<UpdateGameTimerCommand, List<int>>
{
    public Task<List<int>> Handle(UpdateGameTimerCommand request, CancellationToken cancellationToken)
    {
        List<int> gameIdWithTimerExpired = [];
        List<Game> games = gameManager.GetGamesWithTimerStarted();

        foreach (Game game in games)
        {
            int newTimerDuration = game.StartTimer.Duration - request.TimeElapsed;
            if (newTimerDuration <= 0)
            {
                gameIdWithTimerExpired.Add(game.Id);
            }
            gameManager.UpdateStartTimer(game.Id, Math.Max(newTimerDuration, 0));
        }

        return Task.FromResult(gameIdWithTimerExpired);
    }
}
