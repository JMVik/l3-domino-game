using System.Net;
using System.Net.Sockets;

using Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class TcpServer(ILogger<ITcpServer> logger) : ITcpServer
{
    private static int id = 1; // TODO: Autre manière de gérer les id des clients ?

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

    public async Task<IClient> AcceptClientAsync()
    {
        TcpClient tcpClient = await tcpListener!.AcceptTcpClientAsync();
        return new Client(tcpClient, id++, logger);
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