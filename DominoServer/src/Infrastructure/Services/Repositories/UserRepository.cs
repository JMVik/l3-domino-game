using Application.Interfaces;
using Application.Interfaces.Repositories;
using Application.Messages.Commands.User;

using Domain;

using Infrastructure.Database;
using Infrastructure.Database.Entities;

using MediatR;

using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services.Repositories;

public class UserRepository(ApplicationDbContext dbContext) : IUserRepository
{
    public async Task<User> Create(User user, string password, DateTime birthdate)
    {
        UserEntity entity = new()
        {
            Email = user.Email,
            Login = user.Login,
            Password = PasswordHasher.Hash(password),
            Birthdate = birthdate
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
        return PasswordHasher.Verify(password, user.Password);
    }

    public async Task<User> GetById(long id)
    {
        return (await dbContext.Users.FirstAsync(u => u.UserId == id)).ToDomainEntity();
    }

    public async Task<User> UpdateProfile(User user, string pseudo, DateTime birthdate, string nationality)
    {
        UserEntity entity = await dbContext.Users.FirstAsync(u => u.UserId == user.Id);

        user.Login = pseudo;
        user.Birthdate = birthdate;
        //user.Nationality = nationality;

        entity.Login = pseudo;
        entity.Birthdate = birthdate;
        //entity.Nationality = nationality; // TODO: sauvegarder la nationalité
        await dbContext.SaveChangesAsync();
        return entity.ToDomainEntity();
    }

    public async Task<User> GetByLogin(string login)
    {
        return (await dbContext.Users.FirstAsync(u => u.Login.Equals(login))).ToDomainEntity();
    }

    public async Task UpdateScore(User user, int newScore)
    {
        UserEntity entity = await dbContext.Users.FirstAsync(u => u.UserId == user.Id);
        user.Score = newScore;
        entity.Score = newScore;
        await dbContext.SaveChangesAsync();
    }
}
