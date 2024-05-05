using System.Net.Sockets;

using Application.Interfaces;

using Domain;

using DominoCommon.com.domino.common.Scripts.Networking.Frame.NetworkFrame;

using Infrastructure.ExtensionMethods;

namespace Infrastructure.Services;

public class Client(TcpClient tcpClient, int id) : IClient
{
    public int Id { get; } = id;
    public bool IsLoggedIn { get; set; } = false;
    public User? User { get; set; } = null;

    private readonly NetworkStream stream = tcpClient.GetStream();
    
    public bool IsConnected()
    {
        return tcpClient.IsConnected();
    }

    public void CloseConnection()
    {
        tcpClient.Close();
    }

    public async Task<NetworkFrame> ReceiveAsync()
    {
        var buffer = new byte[NetworkFrame.BufferSize];
        int _ = await stream.ReadAsync(buffer.AsMemory(0, NetworkFrame.BufferSize));
        return NetworkFrameProcess.Decode(buffer);
    }

    public async Task SendAsync(NetworkFrame frame)
    {
        byte[] buffer = NetworkFrameProcess.Encode(frame);
        await stream.WriteAsync(buffer);
    }
}
