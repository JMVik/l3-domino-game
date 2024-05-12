using Application.Common;
using Application.Interfaces.Managers;

namespace Application.Messages.Commands.Game;

using Application.Exceptions;
using Domain.Game;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Game;
using MediatR;

public class GamePlaceDominoCommand : ICommand<Unit>
{
    public required int GameId { get; set; }
    public required GameMove Move { get; set; }
}

public class GamePlaceDominoCommandHandler(IGameManager gameManager) : ICommandHandler<GamePlaceDominoCommand, Unit>
{
    public Task<Unit> Handle(GamePlaceDominoCommand request, CancellationToken cancellationToken)
    {
        Game game = gameManager.GetById(request.GameId);
        bool validMovement = game.PlaceDomino(new GameMove(new Domino(request.Move.Domino.Side1, request.Move.Domino.Side2), request.Move.Row, request.Move.Col, request.Move.Orientation, request.Move.PlayerId));
        if (!validMovement) throw new WrongPositionForDominoException("Wrong position for this domino");
        game.NextTurn();
        return Task.FromResult(Unit.Value);
    }
}
