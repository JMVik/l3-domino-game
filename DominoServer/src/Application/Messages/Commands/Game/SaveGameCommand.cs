using Application.Common;
using Application.Interfaces.Managers;

using MediatR;

namespace Application.Messages.Commands.Game;

using Application.Interfaces.Repositories;

using Domain.Game;

public class SaveGameCommand(int gameId) : ICommand
{
    public int GameId { get; set; } = gameId;
}

public class SaveGameCommandHandler(IGameManager gameManager, IGameRepository gameRepository) : ICommandHandler<SaveGameCommand, Unit>
{
    public Task<Unit> Handle(SaveGameCommand request, CancellationToken cancellationToken)
    {
        //Game game = gameManager.GetById(request.GameId) ?? throw new GameNotFoundException($"Game with id {request.GameId} not found");
        //gameRepository.Save(game);
        gameManager.DeleteGame(request.GameId);
        return Task.FromResult(Unit.Value);
    }
}