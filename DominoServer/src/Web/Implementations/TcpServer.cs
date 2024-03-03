using System.Net;
using System.Net.Sockets;
using Web.interfaces;

namespace Web.Implementations;

public class TcpServer : ITcpServer
{
    private TcpListener? tcpListener;

    public void StartListening(int port)
    {
        IPEndPoint endpoint = new(IPAddress.Any, port);
        tcpListener = new TcpListener(endpoint);
        tcpListener.Start();
    }

    public Task<TcpClient> AcceptTcpClientAsync()
    {
        return tcpListener!.AcceptTcpClientAsync();
    }

    public Task RejectConnectionAsync()
    {
        throw new NotImplementedException();
    }

    public bool Running()
    {
        return true;
    }

    public bool ClientWantsToConnect()
    {
        throw new NotImplementedException();
    }
}