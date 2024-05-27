using DominoCommon.com.domino.common.Scripts.Networking.Dto.Friends;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.MessageFrame;
using System.Collections.Generic;
using NativeWebSocket;
using UnityEngine;

public class ClientWebSocket : IClient
{
    private WebSocket socket;

    // Start is called before the first frame update
    public MessageFrameEventHandler EventHandlers { get; } = new();
    public UserDto User { get; } = new();
    public List<FriendDto> Friends { get; } = new();
    public List<FriendRequestDto> FriendRequests { get; } = new();

    public ClientWebSocket(string host, int port)
    {
        socket = new WebSocket($"ws://{host}:{port}");

        socket.OnOpen += () =>
        {
            Debug.Log("Connected");
        };
    }

    public void Start()
    {
        socket.Connect().Wait();
    }

    public void Stop()
    {
        socket.Close().Wait();
    }

    public void AddToSendQueue(MessageFrame frame)
    {
        throw new System.NotImplementedException();
    }

    public void AddToSendQueue(List<MessageFrame> frames)
    {
        throw new System.NotImplementedException();
    }
}
