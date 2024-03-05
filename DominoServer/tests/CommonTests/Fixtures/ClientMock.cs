using System.Net;
using System.Net.Sockets;

namespace CommonTests.Fixtures;

public class ClientMock : IDisposable
{
    public readonly TcpClient TcpClient = new();

    public async Task ConnectToServerAsync(string host, int port)
    {
        IPEndPoint endpoint = new(IPAddress.Parse(host), port);
        await TcpClient.ConnectAsync(endpoint);
    }

    public bool IsConnected()
    {
        return !(TcpClient.Client.Poll(1000, SelectMode.SelectRead) && TcpClient.Client.Available == 0);
    }

    public void Dispose()
    {
        if (TcpClient.Connected)
        {
            TcpClient.Close();
        }
        GC.SuppressFinalize(this);
    }
}
