using Application.Interfaces;
using Application.Interfaces.Managers;
using Application.Interfaces.Repositories;

using Infrastructure.Database;
using Infrastructure.Services;
using Infrastructure.Services.Managers;
using Infrastructure.Services.Repositories;
using Infrastructure.Services.ServerUpdate;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<ApplicationDbContext>(options => options.UseInMemoryDatabase("DominoDb"));
        
        services.AddSingleton<ITcpServer, TcpServer>();
        services.AddSingleton<IMessageFrameHandler, MessageFrameHandler>();

        // Scoped necessary because it consumes scoped service
        services.AddScoped<MessageFrameHandlers>(); 
        services.AddScoped<ServerUpdater>();
        services.AddScoped<LobbyServerUpdater>();
        services.AddScoped<GameServerUpdater>();

        services.AddScoped<IUserRepository, UserRepository>();

        services.AddSingleton<ILobbyManager, LobbyManager>();
        services.AddSingleton<ITimerManager, TimerManager>();
        services.AddSingleton<IClientManager, ClientManager>();
        services.AddSingleton<ITokenManager, TokenManager>();
        services.AddSingleton<IGameManager, GameManager>();

        services.AddSingleton<IChronometer, Chronometer>();
        services.AddSingleton<IChatManager, ChatManager>();

        return services;
    }
}
