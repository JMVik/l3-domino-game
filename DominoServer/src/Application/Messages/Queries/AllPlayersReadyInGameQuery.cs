using Application.Common;
using Application.Interfaces.Managers;

using Domain;

namespace Application.Messages.Queries;

public class AllPlayersReadyInGameQuery : IQuery<bool>
{
    public required int GameId { get; set; }
}

public class AllPlayersReadyInGameQueryQueryHandler(IGameManager gameManager) : IQueryHandler<AllPlayersReadyInGameQuery, bool>
{
    public Task<bool> Handle(AllPlayersReadyInGameQuery request, CancellationToken cancellationToken)
    {
        Game game = gameManager.GetById(request.GameId);
        return Task.FromResult(game.Players.All(gp => gp.IsReady));
    }
}