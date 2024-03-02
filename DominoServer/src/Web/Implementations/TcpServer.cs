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

    public async Task<TcpClient> AcceptTcpClientAsync()
    {
        return await tcpListener!.AcceptTcpClientAsync();
    }
}