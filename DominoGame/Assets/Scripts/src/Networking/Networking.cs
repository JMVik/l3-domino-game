using System;
using System.Security.Authentication;

using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.MessageFrame;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.NetworkFrame;

using UnityEngine;

using WebSocketSharp;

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
#if UNITY_WEBGL
        client = mock ? new ClientMock() : new ClientWebSocket(port, host);
#else
        client = mock ? new ClientMock() : new Client(port, host, useSsl, targetHost);
#endif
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

    private void OnDisable()
    {
        if (!isActive || !IsConnected)
        {
            return;
        }
        client.Stop();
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
