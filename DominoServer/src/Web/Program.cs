using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Web.Database;
using Web.Implementations;
using Web.Interfaces;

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
                ServiceCollection services = new();
                ConfigureServices(services);
                await StartServerAsync(services.BuildServiceProvider(), port, maxClients, CancellationToken.None);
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

    public static void ConfigureServices(IServiceCollection services)
    {
        services.AddLogging(builder => builder.AddConsole());
        services.AddDbContext<ApplicationDbContext>(options => options.UseInMemoryDatabase("DominoDb"));
        services.AddSingleton<ITcpServer, TcpServer>();
        services.AddSingleton<IClientManager, ClientManager>();
    }
}
