using Application.Interfaces.Repositories;

using DominoCommon.com.domino.common.Scripts;

using Infrastructure.Database;
using Infrastructure.Database.Entities;

using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services.Repositories;

public class UserRepository(ApplicationDbContext dbContext) : IUserRepository
{
    public async Task<User> Create(User user, string password)
    {
        UserEntity entity = new()
        {
            Email = user.Email,
            Login = user.Login,
            Password = password // TODO: hash
        };
        await dbContext.Users.AddAsync(entity);
        await dbContext.SaveChangesAsync();
        return entity.ToDomainEntity();
    }

    public async Task<bool> ExistsByEmail(string email)
    {
        return await dbContext.Users.AnyAsync(u => u.Email.Equals(email));
    }
}
