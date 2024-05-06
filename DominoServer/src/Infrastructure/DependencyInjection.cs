using Application.Interfaces;
using Application.Interfaces.Repositories;
using Infrastructure.Database;
using Infrastructure.Database.Entities;
using Infrastructure.DatabaseDbFirst;
using Infrastructure.Services;
using Infrastructure.Services.Repositories;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        //services.AddDbContext<ApplicationDbContext>(options => options.UseInMemoryDatabase("DominoDb"));
        services.AddDbContext<AppDbContext>(options =>
            options.UseMySql("server=185.155.93.105;port=21000;user=admin;password=DoMiN2024B6;database=domino", new MySqlServerVersion(new Version(8, 0, 37))));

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
}
