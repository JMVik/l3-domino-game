using System.Net;
using System.Net.Sockets;

using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Lobby;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;

namespace Web;

public class ClientTest
{
    public TcpClient TcpClient { get; } = new();
    public long UserId { get; set; }
    public Guid ClientToken { get; set; }
    public string ClientLogin { get; } = "ClientTest";
    public string ClientPassword { get; } = "PasswordTest";
    private readonly Mutex mutex = new();

    private NetworkStream? stream;
    private static bool running = true;
    private static int idChoice;

    private readonly List<Choice> choices =
    [
        new Choice(idChoice++, "Exit", _ => running = false),
        new Choice(idChoice++, "Registration", ChoiceLogic.Registration),
        new Choice(idChoice++, "Connection", ChoiceLogic.Connexion),
        new Choice(idChoice++, "Disconnection", ChoiceLogic.Deconnexion),
        new Choice(idChoice++, "Create Lobby", ChoiceLogic.CreateLobby),
        new Choice(idChoice++, "Get all lobbies", ChoiceLogic.GetAllLobbies),
        new Choice(idChoice++, "Join Lobby", ChoiceLogic.JoinLobby),
        new Choice(idChoice++, "Leave Lobby", ChoiceLogic.LeaveLobby),
        new Choice(idChoice++, "Ready Lobby", ChoiceLogic.ReadyLobby),
    ];

    public async Task ConnectAsync(string host, int port)
    {
        IPEndPoint endpoint = new(IPAddress.Parse(host), port);
        Console.WriteLine($"ClientTest trying to connect to {host}:{port}");
        await TcpClient.ConnectAsync(endpoint);
        stream = TcpClient.GetStream();

        Thread thread = new(ThreadListenMessage);
        thread.Start();

        while (running)
        {
            int choiceId = GetChoiceOfUser();
            Choice? choice = choices.FirstOrDefault(c => c.Id == choiceId);
            if (choice is null)
            {
                Console.WriteLine($"ERROR : There is no choice for id {choiceId}");
                continue;
            }
            choice.Handler(this);
        }
        thread.Interrupt();
    }

    private void ThreadListenMessage()
    {
        while (true)
        {
            Thread.Sleep(250);
            MessageFrame frame = Receive();
            mutex.WaitOne();
            Console.WriteLine($"> {frame}");
            ResponseDto response = frame.GetObjectFromMessage<ResponseDto>();
            Console.WriteLine(response.OkResult ? $"> Ok : {response.OkResult}" : $"> Ok : {response.OkResult} {response.ErrorType}");
            Console.WriteLine($"Message : {frame.Message}");
            Console.WriteLine("");
            mutex.ReleaseMutex();

            if (frame.Message.Contains("Token:"))
            {
                ResponseObjectDto<TokenAndIdDto> dto = frame.GetObjectFromMessage<ResponseObjectDto<TokenAndIdDto>>();
                UserId = dto.Object.UserId;
                ClientToken = new Guid(dto.Object.Token);
            }
        }
    }

    public void Send(MessageFrame frame)
    {
        byte[] buffer = MessageFrameProcess.Encode(frame);
        stream!.Write(buffer, 0, buffer.Length);
    }

    public MessageFrame Receive()
    {
        var buffer = new byte[MessageFrame.BufferSize];
        int _ = stream!.Read(buffer, 0, MessageFrame.BufferSize);
        return MessageFrameProcess.Decode(buffer);
    }

    private int GetChoiceOfUser()
    {
        mutex.WaitOne();
        Console.WriteLine("");
        Console.WriteLine("####################");
        foreach (Choice choice in choices)
        {
            Console.WriteLine($"{choice.Id} : {choice.Name}");
        }
        Console.WriteLine("####################");
        mutex.ReleaseMutex();
        int choiceId = int.Parse(Console.ReadLine()!);
        return choiceId;
    }
}

public class Choice(int id, string name, Action<ClientTest> handler)
{   
    public string Name { get; } = name;
    public int Id { get; } = id;
    public Action<ClientTest> Handler { get; } = handler;
}

public static class ChoiceLogic
{
    public static void Registration(ClientTest client)
    {
        RegistrationDto dto = new()
        {
            Email = $"{client.ClientLogin}@test.com",
            Login = client.ClientLogin,
            Password = client.ClientPassword
        };
        client.Send(MessageFrameBuilder.RegistrationFrame(dto));
    }

    public static void Connexion(ClientTest client)
    {
        LoggingDto dto = new()
        {
            Login = client.ClientLogin,
            Password = client.ClientPassword
        };
        client.Send(MessageFrameBuilder.ConnectionFrame(dto));
    }

    public static void Deconnexion(ClientTest client)
    {
        client.Send(MessageFrameBuilder.DisconnectionFrame());
    }

    public static void CreateLobby(ClientTest client)
    {
        CreateLobbyDto dto = new()
        {
            MaxNumberOfPlayer = 4,
            Name = "MonLobby",
            Public = true
        };
        client.Send(MessageFrameBuilder.CreateLobbyFrame(dto));
    }

    public static void GetAllLobbies(ClientTest client)
    {
        client.Send(MessageFrameBuilder.GetAllLobbyFrame());
    }

    public static void JoinLobby(ClientTest client)
    {
        Console.WriteLine("Lobby id ?");
        int lobby = int.Parse(Console.ReadLine()!);
        JoinLobbyDto dto = new()
        {
            LobbyIdToJoin = lobby
        };
        client.Send(MessageFrameBuilder.JoinLobbyFrame(dto));
    }

    public static void LeaveLobby(ClientTest client)
    {
        client.Send(MessageFrameBuilder.LeaveLobbyFrame());
    }

    public static void ReadyLobby(ClientTest client)
    {
        client.Send(MessageFrameBuilder.ReadyLobbyFrame());
    }
}