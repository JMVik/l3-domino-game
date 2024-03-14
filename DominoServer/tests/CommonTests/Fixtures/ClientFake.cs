using System.Net;
using System.Net.Sockets;
using Infrastructure.ExtensionMethods;

namespace CommonTests.Fixtures;

public class ClientFake : IDisposable
{
    public readonly TcpClient TcpClient = new();

    public async Task ConnectToServerAsync(string host, int port)
    {
        IPEndPoint endpoint = new(IPAddress.Parse(host), port);
        await TcpClient.ConnectAsync(endpoint);
    }

    public bool IsConnected()
    {
        return TcpClient.IsConnected();
    }

    public void Dispose()
    {
        if (TcpClient.Connected) TcpClient.Close();
        GC.SuppressFinalize(this);
    }
}
