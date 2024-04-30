using Application.Common;
using Application.Interfaces.Managers;

namespace Application.Messages.Queries;

using Domain;

public class GetStartTimerOfGameQuery : IQuery<Timer?>
{
    public required int GameId { get; set; }
}

public class GetStartTimerOfQueryQueryHandler(IGameManager gameManager) : IQueryHandler<GetStartTimerOfGameQuery, Timer?>
{
    public Task<Timer?> Handle(GetStartTimerOfGameQuery request, CancellationToken cancellationToken)
    {
        if (gameManager.AllPlayersReadyForGame(request.GameId))
        {
            gameManager.StartTimerForGame(request.GameId);
            return Task.FromResult(gameManager.GetStartTimerForGame(request.GameId));
        }

        return Task.FromResult((Timer?)null);
    }
}
