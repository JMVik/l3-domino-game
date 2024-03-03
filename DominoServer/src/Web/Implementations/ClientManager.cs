using System.Net.Sockets;
using Web.interfaces;

namespace Web.Implementations;

public class ClientManager : IClientManager
{
    private const int MaxClients = 10;

    public bool HasEnoughSpaceForAnotherClient()
    {
        return true;
    }

    public void AddClient(TcpClient client)
    {
        throw new NotImplementedException();
    }
}
