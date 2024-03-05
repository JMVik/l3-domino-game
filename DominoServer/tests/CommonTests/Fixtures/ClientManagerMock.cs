using System.Net.Sockets;
using Web.interfaces;

namespace CommonTests.Fixtures;

public class ClientManagerMock : IClientManager
{
    public bool HasEnoughSpaceForAnotherClientReturns { get; set; }
    public bool AddClientCalled { get; private set; }

    public void ConfigureMaxClients(int number)
    {
        
    }

    public bool HasEnoughSpaceForAnotherClient()
    {
        return HasEnoughSpaceForAnotherClientReturns;
    }

    public void AddClient(TcpClient client)
    {
        AddClientCalled = true;
    }
}
