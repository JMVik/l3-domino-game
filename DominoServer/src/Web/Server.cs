using System.Net.Sockets;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Web.interfaces;

namespace Web;

public class Server
{
    private readonly int port;
    private readonly IServiceProvider provider;
    private readonly ITcpServer tcpServer;
    private readonly ILogger<Server> logger;

    public Server(IServiceProvider provider, int port)
    {
        this.provider = provider;
        this.port = port;
        tcpServer = provider.GetRequiredService<ITcpServer>();
        logger = provider.GetRequiredService<ILogger<Server>>();
    }

    public async Task StartAsync()
    {
        tcpServer.StartListening(port);
        logger.LogInformation("Server listening on {port}", port);

        var buffer = new byte[1024];

        using TcpClient client = await tcpServer.AcceptTcpClientAsync();
        logger.LogInformation("New client connected");
        NetworkStream tcpStream = client.GetStream();
        while (true)
        {
            int readTotal = tcpStream.Read(buffer, 0, 1024);
            string message = Encoding.UTF8.GetString(buffer, 0, readTotal);
            Console.WriteLine(message);
        }
    }
}
