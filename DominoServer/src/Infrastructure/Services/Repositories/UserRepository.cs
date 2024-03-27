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

    public async Task<bool> ExistsByLogin(string login)
    {
        return await dbContext.Users.AnyAsync(u => u.Login.Equals(login));
    }

    public async Task<string?> GetUserEmailByLogin(string login)
    {
        UserEntity? user = await dbContext.Users.FirstOrDefaultAsync(u => u.Login.Equals(login));
        return user?.Email;
    }

    public async Task<User?> Login(string login, string password)
    {
        UserEntity? user = await dbContext.Users.FirstOrDefaultAsync(u => u.Login.Equals(login));
        if (user is null || !VerifyPassword(user, password)) return null;
        return user.ToDomainEntity();
    }

    public static bool VerifyPassword(UserEntity user, string password)
    {
        // A changer dans le futur, quand on saura de quelle manière est protégé le mot de passe
        return user.Password.Equals(password);
    }
}
