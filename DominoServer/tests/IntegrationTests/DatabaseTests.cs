using Infrastructure.Database;
using Infrastructure.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using NFluent;

namespace IntegrationTests;

public class DatabaseTests : IDisposable
{
    private readonly ApplicationDbContext dbContext;

    private long userId;

    public DatabaseTests()
    {
        IServiceCollection services = Web.Program.ConfigureServices();
        IServiceProvider provider = services.BuildServiceProvider();
        dbContext = provider.GetRequiredService<ApplicationDbContext>();
    }

    [Fact]
    public async Task CanQueryDatabase()
    {
        userId = long.MaxValue;

        await dbContext.Users.AddAsync(User(userId));
        await dbContext.SaveChangesAsync();

        UserEntity? user = await dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId);
        Check.That(user).IsNotNull();
    }

    private static UserEntity User(long id) => new()
    {
        Login = "Login",
        Password = "Password",
        Email = "email@gmail.com",
        Id = id
    };

    public void Dispose()
    {
        GC.SuppressFinalize(this);
        UserEntity? user = dbContext.Users.FirstOrDefault(u => u.Id == userId);
        if (user is null) return;
        dbContext.Users.Remove(user);
        dbContext.SaveChanges();
    }
}
