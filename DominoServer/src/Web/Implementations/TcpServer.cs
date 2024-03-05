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

    public bool Running(CancellationToken token)
    {
        return !token.IsCancellationRequested;
    }

    public Task<TcpClient> AcceptTcpClientAsync()
    {
        return tcpListener!.AcceptTcpClientAsync();
    }

    public async Task RejectConnectionAsync()
    {
        TcpClient client = await tcpListener!.AcceptTcpClientAsync();
        client.Close();
    }

    public bool ClientWantsToConnect()
    {
        return tcpListener!.Pending();
    }
}