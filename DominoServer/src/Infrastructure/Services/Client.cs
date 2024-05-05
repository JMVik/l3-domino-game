using System.Net.Sockets;

using Application.Interfaces;

using Domain;

using DominoCommon.com.domino.common.Scripts.Networking;

using Infrastructure.ExtensionMethods;

using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

// the logger is temp
public class Client(TcpClient tcpClient, int id, ILogger<TcpServer> logger) : IClient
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
        int _ = await stream.ReadAsync(buffer.AsMemory(0, MessageFrame.BufferSize));
        return MessageFrameProcess.Decode(buffer);
    }

    public async Task SendAsync(MessageFrame frame)
    {
        byte[] buffer = MessageFrameProcess.Encode(frame);
        logger.LogInformation("Send [{type}] to client {clientId} : {message} (size={size})", frame.CommandType, Id, frame.Message, frame.Message.Length);
        await stream.WriteAsync(buffer);
    }
}
