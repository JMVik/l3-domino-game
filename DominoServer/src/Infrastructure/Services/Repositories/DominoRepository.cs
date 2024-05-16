using Application.Interfaces.Repositories;
using Domain.Game;
using Infrastructure.Database;
using Infrastructure.Database.Entities;

using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services.Repositories;

public class DominoRepository(ApplicationDbContext dbContext) : IDominoRepository
{
    public async Task<Domino> Create(Domino domino)
    {
        DominoEntity entity = new()
        {
            Side1 = domino.Side1,
            Side2 = domino.Side2
        };
        await dbContext.Dominos.AddAsync(entity);
        await dbContext.SaveChangesAsync();
        return entity.ToDomainEntity();
    }

    public async Task<Domino> GetById(long id)
    {
        return (await dbContext.Dominos.FirstAsync(u => u.DomId == id)).ToDomainEntity();
    }
}
