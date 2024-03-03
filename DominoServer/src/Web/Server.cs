using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Web.interfaces;

namespace Web;

public class Server
{
    private readonly int port;
    private readonly IServiceProvider provider;
    private readonly ILogger<Server> logger;
    private readonly ITcpServer tcpServer;
    private readonly IClientManager clientManager;

    public Server(IServiceProvider provider, int port)
    {
        this.provider = provider;
        this.port = port;
        tcpServer = provider.GetRequiredService<ITcpServer>();
        logger = provider.GetRequiredService<ILogger<Server>>();
        clientManager = provider.GetRequiredService<IClientManager>();
    }

    public async Task StartAsync()
    {
        tcpServer.StartListening(port);
        logger.LogInformation("Server listening on {port}", port);

        while (tcpServer.Running())
        {
            await CheckForNewClientsAsync();
            await UpdateAsync();
        }
    }

    private async Task UpdateAsync()
    {
        await Task.Delay(1);
    }

    private async Task CheckForNewClientsAsync() 
    {
        if (!tcpServer.ClientWantsToConnect()) return;

        if (clientManager.HasEnoughSpaceForAnotherClient())
        {
            logger.LogInformation("New client connected");
            clientManager.AddClient(await tcpServer.AcceptTcpClientAsync());
        }
        else
        {
            await tcpServer.RejectConnectionAsync();
        }
    }
}
 