using System.Net.Sockets;

namespace Web.interfaces;

public interface IClientManager
{
    bool HasEnoughSpaceForAnotherClient();
    void AddClient(TcpClient client);
}