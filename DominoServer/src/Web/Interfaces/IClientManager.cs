using System.Net.Sockets;

namespace Web.interfaces;

public interface IClientManager
{
    void ConfigureMaxClients(int number);
    bool HasEnoughSpaceForAnotherClient();
    void AddClient(TcpClient client);
}