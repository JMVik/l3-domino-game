using Domain;
using Domain.Game;
using Infrastructure.Database;
using Infrastructure.Database.Entities;
using Infrastructure.Services.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using DominoCommon.com.domino.common.Scripts.Enums;

using NFluent;

namespace IntegrationTests;

public class DatabaseTests : IDisposable
{
    private readonly ApplicationDbContext dbContext;

    private const string UserLogin = "Login";
    private const string UserLogin1 = "Login1";
    private const string UserLogin2 = "Login2";
    private long GameId = 0;

    public DatabaseTests()
    {
        IServiceCollection services = Web.Program.ConfigureServices(new ConfigurationManager());
        IServiceProvider provider = services.BuildServiceProvider();
        dbContext = provider.GetRequiredService<ApplicationDbContext>();
    }

    [Fact]
    public async Task CanQueryDatabase()
    {
        if (!await dbContext.Users.AnyAsync(u => u.Login.Equals(UserLogin)))
        {
            UserEntity userEntity = User();
            await dbContext.Users.AddAsync(userEntity);
            await dbContext.SaveChangesAsync();
        }

        UserEntity? user = await dbContext.Users.FirstOrDefaultAsync(u => u.Login.Equals(UserLogin));
        Check.That(user).IsNotNull();
        Check.That(user!.DateSignup).IsNotEqualTo(DateTime.MinValue);
    }

    [Fact]
    public async Task SuccessSaveGame()
    {
        if (!await dbContext.Users.AnyAsync(u => u.Login.Equals(UserLogin1) || u.Login.Equals(UserLogin2)))
        {
            List<UserEntity> userEntities = Users();
            await dbContext.Users.AddRangeAsync(userEntities);
            await dbContext.SaveChangesAsync();
        }

        List<LobbyPlayer> lobbyPlayers = dbContext.Users.Where(u => u.Login.Equals(UserLogin1) || u.Login.Equals(UserLogin2)).Select(u => new LobbyPlayer(u.ToDomainEntity())).ToList();
        List<GamePlayer> gamePlayers = lobbyPlayers.Select(lobbyPlayer => new GamePlayer(lobbyPlayer)).ToList();

        GameRepository gameRepository = new(dbContext, new MoveRepository(dbContext, new DominoRepository(dbContext)));

        Game game = new(0, gamePlayers, GameMode.UnRanked, 2002);

        game.DistributeDominoes();
        game.PlaceFirstDomino();

        GameId = await gameRepository.Save(game);

        GameEntity? gameEntity = await dbContext.Games.Include(g => g.Moves).FirstOrDefaultAsync(g => g.GameId == GameId);
        Check.That(gameEntity).IsNotNull();
        Check.That(gameEntity!.Moves.Count).IsStrictlyGreaterThan(0);
    }

    private static UserEntity User() => new()
    {
        Login = "Login",
        Password = "Password",
        Email = "email@gmail.com",
    };

    private static List<UserEntity> Users()
    {
        return [
            new UserEntity
            {
                Login = "Login1",
                Password = "Password",
                Email = "email1@gmail.com",
            },
            new UserEntity
            {
                Login = "Login2",
                Password = "Password",
                Email = "email2@gmail.com",
            },
            ];
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
        UserEntity? user = dbContext.Users.FirstOrDefault(u => u.Login.Equals(UserLogin));
        if (user is not null)
        {
            dbContext.Users.Remove(user);
            dbContext.SaveChanges();
        }
        UserEntity? user2 = dbContext.Users.FirstOrDefault(u => u.Login.Equals(UserLogin1));
        if (user2 is not null)
        {
            dbContext.Users.Remove(user2);
            dbContext.SaveChanges();
        }
        UserEntity? user3 = dbContext.Users.FirstOrDefault(u => u.Login.Equals(UserLogin2));
        if (user3 is not null)
        {
            dbContext.Users.Remove(user3);
            dbContext.SaveChanges();
        }
        GameEntity? game = dbContext.Games.FirstOrDefault(g => g.GameId == GameId);
        if (game is not null)
        {
            dbContext.Games.Remove(game);
            dbContext.SaveChanges();
        }
    }
}
