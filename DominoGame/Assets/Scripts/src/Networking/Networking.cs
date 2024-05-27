using System;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.MessageFrame;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.NetworkFrame;
using NativeWebSocket;
using UnityEngine;

public class Networking : MonoBehaviour
{
    public event Action ConnectionEvent;
    public static Networking Instance { get; private set; }
    public bool IsConnected { get; private set; }

    [SerializeField] private int port = 10000;
    [SerializeField] private string host = "127.0.0.1";
    [SerializeField] private bool mock = false;
    [SerializeField] private string targetHost = "domino6b";
    [SerializeField] private bool useSsl = false;

    private IClient client;
    private bool isActive = true;
    private WebSocket socket;

    private void Awake()
    {
        GameObject[] objs = GameObject.FindGameObjectsWithTag("Networking");
        if (objs.Length > 1)
        {
            isActive = false;
            Destroy(gameObject);
            return;
        }

        client = new ClientMock();
        //client = new ClientWebSocket(host, port);
        //client = mock ? new ClientMock() : new Client(port, host, useSsl, targetHost);
        try
        {
            client.Start();
            IsConnected = true;
        }
        catch(Exception ex)
        {
            Debug.Log($"Error while starting client : {ex}");
            IsConnected = false;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private async void Start()
    {
        socket = new WebSocket($"ws://{host}:{port}");
        socket.OnOpen += async () =>
        {
            Debug.Log("Connected");
            await socket.Send(NetworkFrameProcess.Encode(new NetworkFrame(MessageFrameBuilder.ConnectionFrame(
                new LoggingDto()
                {
                    Login = "test",
                    Password = "testtest1"
                }))));
        };
        Debug.Log("Connecting websocket 1");
        await socket.Connect();
        Debug.Log("Connecting websocket 2");
    }
    
    private async void OnDisable()
    {
        if (socket != null)
        {
            Debug.Log("Closing websocket 1");
            await socket.Close();
            Debug.Log("Closing websocket 2");
        }
        if (!isActive || !IsConnected)
        {
            return;
        }
        //client.Stop();
    }

    public void RetryConnection()
    {
        try
        {
            client.Start();
            IsConnected = true;
        } 
        catch (Exception ex)
        {
            Debug.Log($"Error while starting client : {ex}");
            IsConnected = false;
        }
        MainThread.Instance.AddActionToQueue(() => ConnectionEvent?.Invoke());
    }

    public IClient GetClient()
    {
        return client;
    }
}
