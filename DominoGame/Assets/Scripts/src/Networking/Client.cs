using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

using DominoCommon.com.domino.common.Scripts.ExtensionMethods;
using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;
using UnityEngine;

public class Client : IClient
{
    public MessageFrameEventHandler EventHandlers { get; } = new();

    public UserDto User { get; private set; }
    private string userToken;

    private readonly TcpClient tcpClient = new();
    private NetworkStream stream;
    private readonly string host;
    private readonly int port;
    private readonly Queue<MessageFrame> queue = new();
    private bool running = true;
    private Task sendingLoopTask;
    private Task receivingLoopTask;

    public Client(int port, string host)
    {
        this.port = port;
        this.host = host;
    }

    public void Start()
    {
        Debug.Log($"Client trying to connect to {host}:{port}");
        tcpClient.Connect(IPAddress.Parse(host), port);
        Debug.Log("Client connected!");
        stream = tcpClient.GetStream();
        sendingLoopTask = Task.Factory.StartNew(async () => await StartSendingLoopAsync(), TaskCreationOptions.LongRunning);
        receivingLoopTask = Task.Factory.StartNew(async () => await StartReceivingLoopAsync(), TaskCreationOptions.LongRunning);
    }

    private async Task StartReceivingLoopAsync()
    {
        try
        {
            while (running)
            {
                if (!tcpClient.IsThereSomethingToRead()) continue;
                MessageFrame frame = await ReceiveAsync();
                Debug.Log($"Received of type : {frame.CommandType} and subtype : {frame.SubCommandType}");
                if (frame.SubCommandType == FrameCommandType.Connection)
                {
                    SetUser(frame);
                }
                MainThread.Instance.AddActionToQueue(() => EventHandlers.MessageFrameReceive(frame));
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"Error inside receiving loop : {ex}");
        }
    }

    private async Task StartSendingLoopAsync()
    {
        try
        {
            while (running)
            {
                MessageFrame frame;
                lock (queue)
                {
                    if (!queue.Any()) continue;
                    frame = queue.Dequeue();
                }
                Debug.Log($"Need to send {frame.CommandType}");
                await SendAsync(frame);
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"Error inside sending loop : {ex}");
        }
    }

    public void AddToSendQueue(MessageFrame frame)
    {
        lock (queue)
        {
            queue.Enqueue(frame);
        }
    }

    public void Stop()
    {
        running = false;
        sendingLoopTask.Wait();
        receivingLoopTask.Wait();
        stream.Close();
        tcpClient.Close();
        Debug.Log("Client disconnected!");
    }

    private async Task SendAsync(MessageFrame frame)
    {
        byte[] buffer = MessageFrameProcess.Encode(frame);
        await stream.WriteAsync(buffer, 0, buffer.Length);
    }

    private async Task<MessageFrame> ReceiveAsync()
    {
        var buffer = new byte[MessageFrame.BufferSize];
        int _ = await stream.ReadAsync(buffer, 0, MessageFrame.BufferSize);
        return MessageFrameProcess.Decode(buffer);
    }

    private void SetUser(MessageFrame frame)
    {
        ResponseObjectDto<ConnectionResponseDto> dto = frame.GetObjectFromMessage<ResponseObjectDto<ConnectionResponseDto>>();
        if (!dto.OkResult) return;

        User = dto.Object.User;
        userToken = dto.Object.Token;
    }
}
