using Application;
using Application.Common;
using Infrastructure;
using Infrastructure.DatabaseDbFirst;
using Infrastructure.DatabaseDbFirst.Entities;
using Infrastructure.DatabaseDbFirst;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Web;

public class Program
{
    public static async Task Main(string[] args)
    {
        if (args.Length < 2)
        {
            Console.WriteLine("Usage :\n" +
                              "./Program client port addr\n" +
                              "./Program server port maxClients");
            return;
        }



        int port = int.Parse(args[1]);
        switch (args[0])
        {
            case "server":
            {
                int maxClients = int.Parse(args[2]);
                var sp = ConfigureServices().BuildServiceProvider();
                var list = sp.GetRequiredService<AppDbContext>().Users.Include(x => x.Nationality).ToList();
                await StartServerAsync(sp, port, maxClients, CancellationToken.None);
                break;
            }
            case "client":
            {
                ClientTest clientTest = new();
                await clientTest.ConnectAsync(args[2], port);
                break;
            }
        }
    }

    public static async Task StartServerAsync(IServiceProvider provider, int port, int maxClients, CancellationToken token)
    {
        Server server = new(provider, port, maxClients);
        await server.StartAsync(token);
    }

    public static IServiceCollection ConfigureServices()
    {
        ServiceCollection services = [];

        services.AddLogging(builder => builder.AddConsole());
        services.AddScoped<IMessageDispatcher, MessageDispatcher>();
        services.AddInfrastructure();
        services.AddApplication();

        return services;
    }
}
