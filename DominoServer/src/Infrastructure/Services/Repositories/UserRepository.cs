using Application.Exceptions.Connection;
using Application.Interfaces.Repositories;

using Domain;

using Infrastructure.Database;
using Infrastructure.Database.Entities;

using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace Infrastructure.Services.Repositories;

public class UserRepository(ApplicationDbContext dbContext) : IUserRepository
{
    private const string passwordPattern = @"^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d]{8,}$"; // at least one letter, one number, and 8 characters
    private const string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

    public async Task<User> Create(User user, string password, DateTime birthdate)
    {
        if (!Regex.IsMatch(user.Email, emailPattern))
        {
            throw new InvalidRegexEmailException("Email format is invalid.");
        }

        if (user.Login.Length < 2 || user.Login.Length > 20)
        {
            throw new LoginTooLongException("Login is too long. It must be between 2 and 20 characters");
        }

        if (!Regex.IsMatch(password, passwordPattern))
        {
            throw new InvalidRegexPasswordException("Password is invalid. It must be at least 8 characters long and contain at least one letter and one number.");
        }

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
        User user = (await dbContext.Users.FirstAsync(u => u.Id == id)).ToDomainEntity();
        user.NumberOfGamePlayed = await GetNumberOfGamePlayedByUser(user.Id);
        user.NumberOfGameWon = await GetNumberOfGameWonByUser(user.Id);
        user.NumberOfGameLost = await GetNumberOfGameLostByUser(user.Id);
        return user;
    }

    public async Task<User> UpdateProfile(User user, string pseudo, DateTime birthdate, string nationality)
    {
        UserEntity entity = await dbContext.Users.FirstAsync(u => u.Id == user.Id);

        user.Login = pseudo;
        user.Birthdate = birthdate;
        //user.Nationality = nationality;

        entity.Login = pseudo;
        entity.Birthdate = birthdate;
        //entity.Nationality = nationality; // TODO: sauvegarder la nationalité
        await dbContext.SaveChangesAsync();
        return entity.ToDomainEntity();
    }

    public async Task UpdatePassword(User user, string actualPassword, string newPassword)
    {
        UserEntity entity = await dbContext.Users.FirstAsync(u => u.Id == user.Id);

        if (!VerifyPassword(entity, actualPassword))
        {
            throw new WrongPasswordException("The password for the user is not correct");
        }

        if (!Regex.IsMatch(newPassword, passwordPattern))
        {
            throw new InvalidRegexPasswordException("Password is invalid. It must be at least 8 characters long and contain at least one letter and one number.");
        }

        entity.Password = PasswordHasher.Hash(newPassword);
        await dbContext.SaveChangesAsync();
    }

    public async Task<User> GetByLogin(string login)
    {
        return (await dbContext.Users.FirstAsync(u => u.Login.Equals(login))).ToDomainEntity();
    }

    public async Task UpdateScore(User user, int newScore)
    {
        UserEntity entity = await dbContext.Users.FirstAsync(u => u.Id == user.Id);
        user.Score = newScore;
        entity.Score = newScore;
        await dbContext.SaveChangesAsync();
    }

    public async Task<int> GetNumberOfGamePlayedByUser(long id)
    {
        return await dbContext.UserGames.CountAsync(ug => ug.UserId == id);
    }

    public async Task<int> GetNumberOfGameWonByUser(long id)
    {
        return await dbContext.UserGames.CountAsync(ug => ug.UserId == id && ug.Game.WinnerId == id);
    }

    public async Task<int> GetNumberOfGameLostByUser(long id)
    {
        return await dbContext.UserGames.CountAsync(ug => ug.UserId == id && ug.Game.WinnerId != id);
    }
}
