using System.Net.Sockets;

namespace Web.interfaces;

public interface ITcpServer
{
    public void StartListening(int port);
    Task<TcpClient> AcceptTcpClientAsync();
}