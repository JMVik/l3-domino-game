using System.Net.Sockets;

namespace Web.interfaces;

public interface ITcpServer
{
    void StartListening(int port);
    bool Running();
    bool ClientWantsToConnect();
    Task<TcpClient> AcceptTcpClientAsync();
    Task RejectConnectionAsync();
}