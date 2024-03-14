using System.Net.Sockets;

using Application.Interfaces;
using Infrastructure.ExtensionMethods;

namespace Infrastructure.Services;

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
