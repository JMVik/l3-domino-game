using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

using DominoCommon.com.domino.common.Scripts.Networking;

using UnityEngine;

public class Client
{
    public static Client Instance { get; private set; }

    private readonly TcpClient tcpClient = new();
    private NetworkStream stream;
    private readonly string host;
    private readonly int port;
    private readonly Queue<MessageFrame> queue = new();
    private bool running = true;
    private Task sendingLoopTask;
    private Task receivingLoopTask;

    public static void Setup(string host, int port)
    {
        if (Instance != null)
        {
            return;
        }
        Instance = new Client(port, host);
    }

    public void Start()
    {
        Debug.Log($"Client trying to connect to {host}:{port}");
        tcpClient.Connect(IPAddress.Parse(host), port);
        Debug.Log("Client connected!");
        stream = tcpClient.GetStream();
        sendingLoopTask = Task.Factory.StartNew(async () => await StartSendingLoopAsync());
        receivingLoopTask = Task.Factory.StartNew(async () => await StartReceivingLoopAsync());
    }

    private async Task StartReceivingLoopAsync()
    {
        await Task.CompletedTask;
        try
        {
            while (running)
            {
                Thread.Sleep(1000);
                if (tcpClient.Client.Available == 0) continue; // Il n'y a rien à lire
                MessageFrame frame = await ReceiveAsync();
                Debug.Log($"Received of type : {frame.CommandType} and subtype : {frame.SubCommandType}");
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
                Thread.Sleep(1000);
                if (!queue.Any()) continue;
                MessageFrame frame = queue.Dequeue();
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
        queue.Enqueue(frame);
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

    private Client(int port, string host)
    {
        this.port = port;
        this.host = host;
    }
}
