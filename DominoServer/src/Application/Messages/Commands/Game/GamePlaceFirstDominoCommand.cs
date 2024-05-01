using Application.Common;
using Application.Interfaces.Managers;

namespace Application.Messages.Commands.Game;

using Domain.Game;

public class GamePlaceFirstDominoCommand(int gameId) : ICommand<Game>
{
    public int GameId { get; set; } = gameId;
}

public class GamePlaceFirstDominoCommandHandler(IGameManager gameManager) : ICommandHandler<GamePlaceFirstDominoCommand, Game>
{
    public Task<Game> Handle(GamePlaceFirstDominoCommand request, CancellationToken cancellationToken)
    {
        Game game = gameManager.GetById(request.GameId);
        game.PlaceFirstDomino();
        game.NextTurn();
        return Task.FromResult(game);
    }
}
