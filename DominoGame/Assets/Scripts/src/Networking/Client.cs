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
    private TcpClient tcpClient = new();
    private NetworkStream stream;
    private readonly string host;
    private readonly int port;
    private readonly Queue<MessageFrame> queue = new();
    private bool running = true;

    private Client(int port, string host)
    {
        this.port = port;
        this.host = host;
    }

    public async Task StartAsync()
    {
        Debug.Log($"Client trying to connect to {host}:{port}");
        try
        {
            await tcpClient.ConnectAsync(IPAddress.Parse(host), port);
            stream = tcpClient.GetStream();
            Debug.Log("Client connected!");

            while (running)
            {
                Thread.Sleep(1000);
                if (!queue.Any()) continue;
                MessageFrame frame = queue.Dequeue();
                Debug.Log($"Need to send {frame.CommandType}");
                await SendAsync(frame);
            }

            stream.Close();
            tcpClient.Close();
            Debug.Log("Client disconnected!");
        }
        catch (Exception ex)
        {
            Debug.Log($"Exception {ex}");
        }
    }


    public void AddToSendQueue(MessageFrame frame)
    {
        queue.Enqueue(frame);
    }

    public void Stop()
    {
        running = false;
    }

    private async Task SendAsync(MessageFrame frame)
    {
        byte[] buffer = MessageFrameProcess.Encode(frame);
        await stream.WriteAsync(buffer, 0, buffer.Length);
    }

    public static void Setup(string host, int port)
    {
        if (hasBeenSetup)
        {
            throw new ClientAlreadySetupException("Client is already setup");
        }
        Instance = new Client(port, host);
        hasBeenSetup = true;
    }

    public static Client Instance { get; private set; }
    private static bool hasBeenSetup;
}
