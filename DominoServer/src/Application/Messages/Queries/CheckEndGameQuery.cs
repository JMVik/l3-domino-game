using Application.Common;
using Application.Interfaces.Managers;

using Domain.Game;

namespace Application.Messages.Queries;

public class CheckEndGameQuery(int gameId) : IQuery<bool>
{
    public int GameId { get; set; } = gameId;
}

public class CheckEndGameQueryHandler(IGameManager gameManager) : IQueryHandler<CheckEndGameQuery, bool>
{
    public Task<bool> Handle(CheckEndGameQuery request, CancellationToken cancellationToken)
    {
        Game game = gameManager.GetById(request.GameId);

        return Task.FromResult(game.CheckEndGame());
    }
}
