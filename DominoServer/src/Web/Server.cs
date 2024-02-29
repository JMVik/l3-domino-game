using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Web;

public class Server
{
    private readonly TcpListener listener;
    private int port;

    public Server(int port, string? host = null)
    {
        this.port = port;
        IPEndPoint endpoint = new(host is null ? IPAddress.Any : IPAddress.Parse(host), port);
        listener = new TcpListener(endpoint);
    }

    public async Task StartAsync()
    {
        listener.Start();
        Console.WriteLine($"Server listening on {port}");

        var buffer = new byte[1024];

        using TcpClient client = await listener.AcceptTcpClientAsync();
        Console.WriteLine("New client connected !");
        NetworkStream tcpStream = client.GetStream();
        while (true)
        {
            int readTotal = tcpStream.Read(buffer, 0, 1024);
            string message = Encoding.UTF8.GetString(buffer, 0, readTotal);
            Console.WriteLine(message);
        }
    }
}
