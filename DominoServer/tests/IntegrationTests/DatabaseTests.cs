using Infrastructure.Database;
using Infrastructure.Database.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using NFluent;

namespace IntegrationTests;

public class DatabaseTests : IDisposable
{
    private readonly ApplicationDbContext dbContext;

    private const string UserLogin = "Login";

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

    private static UserEntity User() => new()
    {
        Login = "Login",
        Password = "Password",
        Email = "email@gmail.com",
    };

    public void Dispose()
    {
        GC.SuppressFinalize(this);
        UserEntity? user = dbContext.Users.FirstOrDefault(u => u.Login.Equals(UserLogin));
        if (user is null) return;
        dbContext.Users.Remove(user);
        dbContext.SaveChanges();
    }
}
