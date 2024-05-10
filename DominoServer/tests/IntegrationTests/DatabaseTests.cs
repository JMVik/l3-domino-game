using Infrastructure.DatabaseDbFirst;
using Infrastructure.DatabaseDbFirst.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using NFluent;

namespace IntegrationTests;

public class DatabaseTests : IDisposable
{
    private readonly AppDbContext dbContext;

    private long userId;

    public DatabaseTests()
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets<Web.Program>()
            .AddJsonFile("appsettings.json")
            .Build();

        IServiceCollection services = Web.Program.ConfigureServices(configuration);
        IServiceProvider provider = services.BuildServiceProvider();
        dbContext = provider.GetRequiredService<AppDbContext>();
    }

    [Fact]
    public async Task CanQueryDatabase()
    {
        userId = long.MaxValue;

        await dbContext.Users.AddAsync(User(userId));
        await dbContext.SaveChangesAsync();

        UserEntity? user = await dbContext.Users.FirstOrDefaultAsync(u => u.UserId == userId);
        Check.That(user).IsNotNull();
    }

    private static UserEntity User(long id) => new()
    {
        Login = "Login",
        Password = "Password",
        Email = "email@gmail.com",
        UserId = id
    };

    public void Dispose()
    {
        GC.SuppressFinalize(this);
        UserEntity? user = dbContext.Users.FirstOrDefault(u => u.UserId == userId);
        if (user is null) return;
        dbContext.Users.Remove(user);
        dbContext.SaveChanges();
    }
}
