using System.Net.Sockets;
using Web.interfaces;

namespace Web.Implementations;

public class ClientManager : IClientManager
{
    public int MaxClients { get; private set; }
    private List<TcpClient>? clients;

    public void ConfigureMaxClients(int maxClients)
    {
        MaxClients = maxClients;
        clients = new List<TcpClient>(maxClients);
    }

    public bool HasEnoughSpaceForAnotherClient()
    {
        return clients!.Count < MaxClients;
    }

    public void AddClient(TcpClient client)
    {
        clients!.Add(client);
    }
}
