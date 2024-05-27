using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Friends;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;
using DominoCommon.com.domino.common.Scripts.Networking.Frame;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.MessageFrame;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.NetworkFrame;
//using WebSocketSharp;
using NativeWebSocket;
using MikeSchweitzer.WebSocket;
using UnityEngine;

public class ClientWebSocket : IClient
{
    public MessageFrameEventHandler EventHandlers { get; } = new();
    public UserDto User { get; private set; } = new();
    public List<FriendDto> Friends { get; private set; } = new();
    public List<FriendRequestDto> FriendRequests { get; private set; } = new();

    //private readonly WebSocket webSocket;
    private readonly WebSocketConnection webSocket = new();
    private readonly string host;
    private readonly int port;
    private readonly Queue<NetworkFrame> queue = new();
    private Guid userToken;
    private Task sendingLoopTask;
    private bool running = true;

    public ClientWebSocket(int port, string host)
    {
        this.host = host;
        this.port = port;
        webSocket.MessageReceived += OnMessageCallback;
        //webSocket = new WebSocket($"wss://{port}:{port}");
        //webSocket.SslConfiguration.EnabledSslProtocols = SslProtocols.Tls12;
        //webSocket.OnOpen += OnOpenCallback;
        //webSocket.OnMessage += OnMessageCallback;
    }

    public void Start()
    {
        Debug.Log($"Client trying to connect to {host}:{port}");

        webSocket.Connect($"wss://{port}:{port}");
        Debug.Log("Connected ?");
        sendingLoopTask = Task.Factory.StartNew(async () => await StartSendingLoopAsync(), TaskCreationOptions.LongRunning);
        //await webSocket.Connect();
    }

    public void Stop()
    {
        running = false;
        sendingLoopTask.Wait();
        webSocket.Disconnect();
        //await webSocket.Close();
        //webSocket.OnOpen -= OnOpenCallback;
        //webSocket.OnMessage -= OnMessageCallback;
        webSocket.MessageReceived -= OnMessageCallback;
        Debug.Log("Client disconnected!");
    }

    public void AddToSendQueue(MessageFrame frame)
    {
        lock (queue)
        {
            queue.Enqueue(new NetworkFrame(frame, User?.Id ?? 0, userToken));
        }
    }

    public void AddToSendQueue(List<MessageFrame> frames)
    {
        lock (queue)
        {
            queue.Enqueue(new NetworkFrame(frames, User?.Id ?? 0, userToken));
        }
    }

    private async Task StartSendingLoopAsync()
    {
        try
        {
            while (running)
            {
                NetworkFrame frame;
                lock (queue)
                {
                    if (!queue.Any()) continue;
                    frame = queue.Dequeue();
                }

                List<string> commandTypes = frame.Frames.Select(f => f.CommandType.ToString()).ToList();
                Debug.Log($"Need to send [{string.Join(", ", commandTypes)}]");
                webSocket.AddOutgoingMessage(NetworkFrameProcess.Encode(frame));
            }
        } 
        catch (Exception ex)
        {
            Debug.LogError($"Error inside sending loop : {ex}");
        }
        await Task.CompletedTask;
    }

    private void CacheResults(MessageFrame frame)
    {
        switch (frame.SubCommandType)
        {
            case FrameCommandType.Connection:
                SetUser(frame);
                break;
            case FrameCommandType.GetAllFriends:
                ResponseObjectDto<FriendsDto> responseFriends = frame.GetObjectFromMessage<ResponseObjectDto<FriendsDto>>();
                if (responseFriends.OkResult) Friends = responseFriends.Object.Friends;
                break;
            case FrameCommandType.GetAllFriendRequests:
                ResponseObjectDto<FriendRequestsDto> responseFriendRequests = frame.GetObjectFromMessage<ResponseObjectDto<FriendRequestsDto>>();
                if (responseFriendRequests.OkResult) FriendRequests = responseFriendRequests.Object.FriendRequests;
                break;
        }
    }

    private void SetUser(MessageFrame frame)
    {
        ResponseObjectDto<ConnectionResponseDto> dto = frame.GetObjectFromMessage<ResponseObjectDto<ConnectionResponseDto>>();
        if (!dto.OkResult) return;

        User = dto.Object.User;
        userToken = new Guid(dto.Object.Token);
    }

    //private void OnOpenCallback(object sender, EventArgs e)
    private void OnOpenCallback()
    {
        Debug.Log("Client connected");
    }

    //private void OnMessageCallback(object sender, MessageEventArgs e)
    //private void OnMessageCallback(byte[] data)
    private void OnMessageCallback(WebSocketConnection connection, WebSocketMessage message)
    {
        //NetworkFrame networkFrame = NetworkFrameProcess.Decode(e.RawData, false);
        //NetworkFrame networkFrame = NetworkFrameProcess.Decode(data, false);
        NetworkFrame networkFrame = NetworkFrameProcess.Decode(message.Bytes, false);
        foreach (MessageFrame frame in networkFrame.Frames)
        {
            Debug.Log($"Received of type : {frame.CommandType} and subtype : {frame.SubCommandType}");
            CacheResults(frame);
            MainThread.Instance.AddActionToQueue(() => EventHandlers.MessageFrameReceive(frame));
        }
    }
}
