using System.Net.Sockets;
using Web.ExtensionMethods;
using Web.Interfaces;

namespace Web.Implementations;

public class Client : IClient
{
    private readonly TcpClient tcpClient;
    private readonly NetworkStream stream;

    public Client(TcpClient tcpClient)
    {
        this.tcpClient = tcpClient;
        stream = tcpClient.GetStream();
    }

    public int Read(byte[] buffer, int offset, int count)
    {
        return stream.Read(buffer, offset, count);
    }

    public bool IsConnected()
    {
        return tcpClient.IsConnected();
    }
}
