using System.Net.Sockets;
using Web.interfaces;

namespace Web.Implementations;

public class ClientManager : IClientManager
{
    public int MaxClients { get; private set; }
    private readonly List<TcpClient> clients = new();

    public void ConfigureMaxClients(int maxClients)
    {
        clients.Capacity = maxClients;
        MaxClients = maxClients;
    }

    public bool HasEnoughSpaceForAnotherClient()
    {
        return clients.Count < MaxClients;
    }

    public void AddClient(TcpClient client)
    {
        clients.Add(client);
    }
}
