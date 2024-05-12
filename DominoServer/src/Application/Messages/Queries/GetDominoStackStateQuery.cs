using Application.Common;
using Application.Interfaces.Managers;

using Domain.Game;

namespace Application.Messages.Queries;

public class GetDominoStackStateQuery(int gameId) : IQuery<bool>
{
    public int GameId { get; set; } = gameId;
}

public class GetDominoStackStateQueryHandler(IGameManager gameManager) : IQueryHandler<GetDominoStackStateQuery, bool>
{
    public Task<bool> Handle(GetDominoStackStateQuery request, CancellationToken cancellationToken)
    {
        Game game = gameManager.GetById(request.GameId);

        return Task.FromResult(game.Stack.IsEmpty());
    }
}
