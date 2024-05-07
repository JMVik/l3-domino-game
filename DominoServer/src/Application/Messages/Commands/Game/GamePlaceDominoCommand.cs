using Application.Common;
using Application.Interfaces.Managers;

namespace Application.Messages.Commands.Game;

using Domain.Game;
using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Game;

public class GamePlaceDominoCommand : ICommand<Game>
{
    public required Game Game { get; set; }
    public PlayActionType PlayActionType { get; set; }
    public long IdUserPlayed { get; set; }
    public required MovesDto Move { get; set; }
}

public class GamePlaceDominoCommandHandler(IGameManager gameManager) : ICommandHandler<GamePlaceDominoCommand, Game>
{
    public Task<Game> Handle(GamePlaceDominoCommand request, CancellationToken cancellationToken)
    {
        request.Game.PlaceDomino(new GameMove(new Domino(request.Move.Domino.Side1, request.Move.Domino.Side2), request.Move.Col, request.Move.Row, request.Move.Orientation, request.Move.PlayerId));
        request.Game.NextTurn();
        return Task.FromResult(request.Game);
    }
}
