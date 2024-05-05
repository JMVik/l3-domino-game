using System.Net.Sockets;

using Application.Interfaces;

using Domain;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.MessageFrame;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.NetworkFrame;

using Infrastructure.ExtensionMethods;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class Client(TcpClient tcpClient, int id, ILogger<ITcpServer> logger) : IClient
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
        foreach (MessageFrame messageFrame in frame.Frames)
        {
            logger.LogInformation("Sending [{commandType}] to client {clientId} : {message}", messageFrame.CommandType, Id, messageFrame.Message);
        }
        byte[] buffer = NetworkFrameProcess.Encode(frame);
        await stream.WriteAsync(buffer);
    }
}
