using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using Web.Implementations;
using Web.interfaces;

namespace Web;

public class Program
{
    public static async Task Main(string[] args)
    {
        if (args.Length < 2)
        {
            Console.WriteLine("Usage :\n" +
                              "./Program client port addr\n" +
                              "./Program server port");
            return;
        }

        int port = int.Parse(args[1]);
        switch (args[0])
        {
            case "server":
            {
                ServiceCollection services = new();
                ConfigureServices(services);
                await StartServerAsync(services.BuildServiceProvider(), port);
                break;
            }
            case "client":
            {
                Client client = new();
                await client.ConnectAsync(args[2], port);
                break;
            }
        }
    }

    public static async Task StartServerAsync(IServiceProvider provider, int port)
    {
        Server server = new(provider, port);
        await server.StartAsync();
    }

    public static void ConfigureServices(IServiceCollection services)
    {
        services.AddLogging(builder => builder.AddConsole());
        services.AddSingleton<ITcpServer, TcpServer>();
        services.AddSingleton<IClientManager, ClientManager>();
    }
}
