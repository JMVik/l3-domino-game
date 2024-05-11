using Application.Common;
using Application.Interfaces.Managers;

namespace Application.Messages.Commands.Game;

using Application.Exceptions;
using Domain.Game;

public class GameDrawDominoCommand : ICommand<Domino>
{
    public required Game Game { get; set; }
    public required long IdUserPlayed { get; set; }
}

public class GGameDrawDominoCommandHandler(IGameManager gameManager) : ICommandHandler<GameDrawDominoCommand, Domino>
{
    public Task<Domino> Handle(GameDrawDominoCommand request, CancellationToken cancellationToken)
    {
        Domino? domino = request.Game.Draw(request.IdUserPlayed) ?? throw new EmptyStackException("The stack is empty");
        request.Game.NextTurn();
        return Task.FromResult(domino!);
    }
}
