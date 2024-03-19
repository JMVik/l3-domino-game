using System.Text;

using Application.Interfaces;

using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class ClientManager : IClientManager
{
    public int MaxClients { get; private set; }
    private readonly List<IClient> clients = new();
    private readonly ILogger<ClientManager> logger;

    public ClientManager(ILogger<ClientManager> logger)
    {
        this.logger = logger;
    }

    public void ConfigureMaxClients(int maxClients)
    {
        MaxClients = maxClients;
    }

    public bool HasEnoughSpaceForAnotherClient()
    {
        return clients.Count < MaxClients;
    }

    public void HandleNewClient(IClient newClient)
    {
        clients.Add(newClient);
        Thread thread = new(ThreadHandleClient);
        thread.Start(newClient);
    }

    private void ThreadHandleClient(object? obj)
    {
        if (obj is not IClient client) return;
        logger.LogInformation("Thread created for new client");
        var buffer = new byte[1024];

        // Générer le token et lui envoyer

        while (client.IsConnected())
        {
            int readTotal = client.Read(buffer, 0, 1024);
            string message = Encoding.UTF8.GetString(buffer, 0, readTotal);
            logger.LogInformation("Message from client {client} : {message}", client, message);
        }

        clients.Remove(client);
    }
}
