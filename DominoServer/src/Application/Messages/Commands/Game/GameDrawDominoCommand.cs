using Application.Common;
using Application.Interfaces.Managers;

namespace Application.Messages.Commands.Game;

using Application.Exceptions;
using Domain.Game;

public class GameDrawDominoCommand : ICommand<Domino>
{
    public required int GameId { get; set; }
    public required long IdUserPlayed { get; set; }
}

public class GGameDrawDominoCommandHandler(IGameManager gameManager) : ICommandHandler<GameDrawDominoCommand, Domino>
{
    public Task<Domino> Handle(GameDrawDominoCommand request, CancellationToken cancellationToken)
    {
        Game game = gameManager.GetById(request.GameId);
        Domino? domino = game.Draw(request.IdUserPlayed) ?? throw new EmptyStackException("The stack is empty");
        game.NextTurn();
        return Task.FromResult(domino!);
    }
}
