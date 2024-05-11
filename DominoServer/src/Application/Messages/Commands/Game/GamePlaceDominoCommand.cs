using Application.Common;
using Application.Interfaces.Managers;

namespace Application.Messages.Commands.Game;

using Application.Exceptions;
using Domain.Game;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Game;

public class GamePlaceDominoCommand : ICommand<bool>
{
    public required Game Game { get; set; }
    public required MoveDto Move { get; set; }
}

public class GamePlaceDominoCommandHandler(IGameManager gameManager) : ICommandHandler<GamePlaceDominoCommand, bool>
{
    public Task<bool> Handle(GamePlaceDominoCommand request, CancellationToken cancellationToken)
    {
        bool validMovement = request.Game.PlaceDomino(new GameMove(new Domino(request.Move.Domino.Side1, request.Move.Domino.Side2), request.Move.Row, request.Move.Col, request.Move.Orientation, request.Move.PlayerId));
        if (!validMovement) throw new WrongPositionForDominoException("Wrong position for this domino");
        request.Game.NextTurn();
        return Task.FromResult(validMovement);
    }
}
