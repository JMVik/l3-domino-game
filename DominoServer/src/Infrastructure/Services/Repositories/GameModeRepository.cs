using Application.Interfaces.Repositories;

using Infrastructure.Database;
using Infrastructure.Database.Entities;

using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services.Repositories;

public class GameModeRepository(ApplicationDbContext dbContext) : IGameModeRepository
{
    public async Task<string> Create(string name)
    {
        GameModeEntity entity = new()
        {
            Name = name,
        };
        await dbContext.GameModes.AddAsync(entity);
        await dbContext.SaveChangesAsync();
        return entity.ToDomainEntity();
    }

    public async Task<string> GetById(long id)
    {
        return (await dbContext.GameModes.FirstAsync(u => u.GameModeId == id)).ToDomainEntity();
    }
}
