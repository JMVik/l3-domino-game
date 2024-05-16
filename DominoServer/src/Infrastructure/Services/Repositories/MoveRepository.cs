using Application.Interfaces.Repositories;
using Domain.Game;
using Infrastructure.Database;
using Infrastructure.Database.Entities;

using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services.Repositories;

public class MoveRepository(ApplicationDbContext dbContext) : IMoveRepository
{
    public async Task<GameMove> Create(GameMove move)
    {
        DominoEntity domEntity = new()
        {
            Side1 = move.Domino.Side1,
            Side2 = move.Domino.Side2
        };
        await dbContext.Dominos.AddAsync(domEntity);
        await dbContext.SaveChangesAsync();

        MoveEntity moveEntity = new()
        {
            Row = move.Row,
            Col = move.Col,
            Orientation = move.Orientation,
            DominoId = domEntity.DomId,
            UserId = move.PlayerId,
        };
        await dbContext.Moves.AddAsync(moveEntity);
        await dbContext.SaveChangesAsync();
        return moveEntity.ToDomainEntity();
    }

    public async Task<GameMove> GetById(long id)
    {
        return (await dbContext.Moves.FirstAsync(u => u.MoveId == id)).ToDomainEntity();
    }
}
