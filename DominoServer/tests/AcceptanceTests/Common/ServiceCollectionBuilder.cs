using Application.Interfaces;

using CommonTests.Fixtures;

using Infrastructure.Database;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace AcceptanceTests.Common;

public static class ServiceCollectionBuilder
{
    public static IServiceCollection BuildServices()
    {
        return Web.Program.ConfigureServices()
            .ConfigureInMemoryDatabase()
            .SubstituteServices();
    }

    private static IServiceCollection ConfigureInMemoryDatabase(this IServiceCollection services)
    {
        ServiceProvider serviceProvider = new ServiceCollection()
            .AddEntityFrameworkInMemoryDatabase()
            .BuildServiceProvider();

        services.AddDbContext<ApplicationDbContext>((_, options) =>
        {
            options.UseInMemoryDatabase("test-db");
            options.UseInternalServiceProvider(serviceProvider);
        });

        return services;
    }

    private static IServiceCollection SubstituteServices(this IServiceCollection services)
    {
        return services
            .ReplaceService<ITcpServer, TcpServerMock>();
    }

    private static IServiceCollection ReplaceService<T, U>(this IServiceCollection services)
    {
        ServiceDescriptor servideDescriptor = services.FirstOrDefault(o => o.ServiceType == typeof(T)) ?? throw new Exception($"No service of type {typeof(T).Name} was found.");
        services.Replace(new ServiceDescriptor(typeof(T), _ => Activator.CreateInstance(typeof(U))!, servideDescriptor.Lifetime));
        return services;
    }
}