using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Web;

public class ClientTest
{
    private readonly TcpClient tcpClient;

    public ClientTest()
    {
        tcpClient = new TcpClient();
    }

    public async Task ConnectAsync(string host, int port)
    {
        IPEndPoint endpoint = new(IPAddress.Parse(host), port);
        Console.WriteLine($"ClientTest trying to connect to {host}:{port}");
        await tcpClient.ConnectAsync(endpoint);
        await using NetworkStream stream = tcpClient.GetStream();
        var buffer = new byte[1024];
        while (true)
        {
            string? msg = Console.ReadLine();
            if (msg is null) continue;
            Encoding.UTF8.GetBytes(msg, buffer);
            await stream.WriteAsync(buffer, 0, msg.Length);
        }
    }
}