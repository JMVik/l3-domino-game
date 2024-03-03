using CommonTests.Fixtures;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Web.interfaces;

namespace AcceptanceTests.Common;

public static class ServiceCollectionBuilder
{
    public static IServiceCollection BuildServices()
    {
        ServiceCollection services = new();
        Web.Program.ConfigureServices(services);
        return services.SubstituteServices();
    }

    private static IServiceCollection SubstituteServices(this IServiceCollection services)
    {
        return services
            .ReplaceService<ITcpServer, TcpServerMock>()
            .ReplaceService<IClientManager, ClientManagerMock>();
    }

    private static IServiceCollection ReplaceService<T, U>(this IServiceCollection services)
    {
        ServiceDescriptor? servideDescriptor = services.FirstOrDefault(o => o.ServiceType == typeof(T));
        if (servideDescriptor == null)
        {
            throw new Exception($"No service of type {typeof(T).Name} was found.");
        }
        services.Replace(new ServiceDescriptor(typeof(T), _ => Activator.CreateInstance(typeof(U))!, servideDescriptor.Lifetime));
        return services;
    }
}