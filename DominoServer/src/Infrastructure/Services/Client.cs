using System.Net.Sockets;

using Application.Interfaces;

using DominoCommon.com.domino.common.Scripts;
using DominoCommon.com.domino.common.Scripts.Networking;
using Infrastructure.DatabaseDbFirst.Entities;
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

    public async Task<MessageFrame> ReceiveAsync()
    {
        var buffer = new byte[MessageFrame.BufferSize];
        int _ = await stream.ReadAsync(buffer, 0, MessageFrame.BufferSize);
        return MessageFrameProcess.Decode(buffer);
    }

    public async Task SendAsync(MessageFrame frame)
    {
        byte[] buffer = MessageFrameProcess.Encode(frame);
        await stream.WriteAsync(buffer, 0, buffer.Length);
    }
}
