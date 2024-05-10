using Application.Interfaces.Repositories;
using Application.Messages.Commands.User;
using DominoCommon.com.domino.common.Scripts;

using Infrastructure.DatabaseDbFirst;
using Infrastructure.DatabaseDbFirst.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services.Repositories;

public class UserRepository(AppDbContext dbContext) : IUserRepository
{
    public async Task<User> Create(User user, string password)
    {
        UserEntity entity = new()
        {
            Email = user.Email,
            Login = user.Login,
            UserAvatar = "avatar",//test
            DateSignup = DateTime.Now,//test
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

    public async Task<User> GetById(long id)
    {
        return (await dbContext.Users.FirstAsync(u => u.UserId==id)).ToDomainEntity();
    }

    public async Task<Unit> UpdateProfile(UpdateUserInfoCommand command)
    {
        Unit unit;
        long id = command.Client.User!.Id;
        //await... pour ecrire les modifs dans la bdd ssi le champ n'est pas null
        return unit;
    }
}
