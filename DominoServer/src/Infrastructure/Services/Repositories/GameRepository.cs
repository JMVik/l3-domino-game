using Application.Interfaces.Repositories;
using Domain.Game;
using Infrastructure.Database;
using Infrastructure.Database.Entities;

namespace Infrastructure.Services.Repositories;

public class GameRepository(ApplicationDbContext dbContext, IMoveRepository moveRepository) : IGameRepository
{
    public async Task<long> Save(Game game)
    {
        GameEntity entity = new()
        {
            StartTime = game.StartTime,
            EndTime = game.EndTime,
            GameMode = game.Mode,
            Bet = game.TotalBet,
            GameDuration = 600,
            TurnDuration = 30
        };
        await dbContext.Games.AddAsync(entity);
        await dbContext.SaveChangesAsync();

        await moveRepository.Create(entity.GameId, game.MoveHistory);

        return entity.GameId;
    }
}
