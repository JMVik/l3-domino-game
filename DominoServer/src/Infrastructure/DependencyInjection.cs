using Application.Interfaces;
using Application.Interfaces.Repositories;
using Infrastructure.DatabaseDbFirst;
using Infrastructure.Services;
using Infrastructure.Services.Repositories;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.ConfigureDatabase(configuration);
        services.AddSingleton<ITcpServer, TcpServer>();
        services.AddSingleton<IClientManager, ClientManager>();
        services.AddSingleton<ITokenManager, TokenManager>();
        services.AddSingleton<IMessageFrameHandler, MessageFrameHandler>();

        services.AddScoped<MessageFrameHandlers>(); // Scoped necessary because it consumes scoped service
        services.AddScoped<IUserRepository, UserRepository>();

        services.AddSingleton<ILobbyManager, LobbyManager>();
        services.AddSingleton<ITimerManager, TimerManager>();
        services.AddSingleton<IChronometer, Chronometer>();
        services.AddSingleton<IChatManager, ChatManager>();

        return services;
    }
    private static void ConfigureDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        string? param = configuration["UseInMemoryDatabase"];
        bool hasInMemoryDatabase = param?.Equals("True") ?? false;
        string? mysqlConnectionString = configuration.GetConnectionString("MySqlConnection");

        if (!hasInMemoryDatabase && !string.IsNullOrWhiteSpace(mysqlConnectionString))
        {
            services.AddDbContext<AppDbContext>(options => options.UseMySql(mysqlConnectionString, ServerVersion.AutoDetect(mysqlConnectionString)));
        }
        else
        {
            services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("DominoDb"));
        }
    }

}
