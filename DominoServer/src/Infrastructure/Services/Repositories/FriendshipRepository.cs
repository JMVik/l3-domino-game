using Application.Interfaces.Repositories;

using Infrastructure.Database;
using Infrastructure.Database.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services.Repositories;

public class FriendshipRepository(ApplicationDbContext dbContext) : IFriendshipRepository
{
    public async Task CreateFriendship(long userId1, long userId2)
    {
        await dbContext.Friendships.AddRangeAsync([
            new FriendshipEntity
            {
                UserId = userId1,
                FriendId = userId2
            },
            new FriendshipEntity
            {
                UserId = userId2,
                FriendId = userId1
            }
        ]);
        await dbContext.SaveChangesAsync();
    }

    public async Task<bool> Exist(long userId1, long userId2)
    {
        return await dbContext.Friendships.AnyAsync(f => f.UserId == userId1 && f.FriendId == userId2);
    }
}
