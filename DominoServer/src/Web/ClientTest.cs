using System.Net;
using System.Net.Sockets;

using DominoCommon.com.domino.common.Scripts;
using DominoCommon.com.domino.common.Scripts.ExtensionMethods;
using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Lobby;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;

namespace Web;

public class ClientTest
{
    public TcpClient TcpClient { get; } = new();
    public int ClientId { get; private set; }
    public Guid ClientToken { get; private set; }
    private NetworkStream? stream;

    private readonly List<Choice> choices =
    [
        new Choice(1, "Registration", ChoiceLogic.Registration),
        new Choice(2, "Connexion", ChoiceLogic.Connexion),
        new Choice(3, "Deconnexion", ChoiceLogic.Deconnexion),
        new Choice(4, "Create Lobby", ChoiceLogic.CreateLobby),
        new Choice(5, "Get all lobbies", ChoiceLogic.GetAllLobbies),
    ];

    public async Task ConnectAsync(string host, int port)
    {
        IPEndPoint endpoint = new(IPAddress.Parse(host), port);
        Console.WriteLine($"ClientTest trying to connect to {host}:{port}");
        await TcpClient.ConnectAsync(endpoint);
        stream = TcpClient.GetStream();

        MessageFrame frame = Receive();
        Console.WriteLine($"> {frame}");
        TokenAndIdDto tokenAndId = frame.Message.FromJsonToObject<TokenAndIdDto>();
        ClientId = tokenAndId.Id;
        ClientToken = new Guid(tokenAndId.Token);
        Console.WriteLine($"> [Id, Token] : [{tokenAndId.Id}, {tokenAndId.Token}]");

        while (true)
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
    }

    public void Send(MessageFrame frame)
    {
        byte[] buffer = MessageFrameProcess.Encode(frame);
        stream!.WriteAsync(buffer, 0, buffer.Length);
    }

    public MessageFrame Receive()
    {
        var buffer = new byte[MessageFrame.BufferSize];
        int _ = stream!.Read(buffer, 0, MessageFrame.BufferSize);
        return MessageFrameProcess.Decode(buffer);
    }

    private int GetChoiceOfUser()
    {
        Console.WriteLine("");
        Console.WriteLine("####################");
        foreach (Choice choice in choices)
        {
            Console.WriteLine($"{choice.Id} : {choice.Name}");
        }
        Console.Write("Choice ? ");
        int choiceId = int.Parse(Console.ReadLine()!);
        Console.WriteLine("");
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
            Email = "test@test.com",
            Login = "test",
            Password = "test"
        };
        client.Send(new MessageFrame(FrameCommandType.Registration, dto.ToJson()));
        ShowResponse(client);
    }

    public static void Connexion(ClientTest client)
    {
        LoggingDto dto = new()
        {
            Login = "test",
            Password = "test"
        };
        client.Send(new MessageFrame(FrameCommandType.Connexion, dto.ToJson()));
        ShowResponse(client);
    }

    public static void Deconnexion(ClientTest client)
    {
        client.Send(new MessageFrame(FrameCommandType.Deconnexion, string.Empty));
        ShowResponse(client);
    }

    public static void CreateLobby(ClientTest client)
    {
        CreateLobbyDto dto = new()
        {
            Creator = new LobbyPlayer
            {
                ClientId = client.ClientId,
                Login = "test"
            },
            MaxNumberOfPlayer = 4
        };
        client.Send(new MessageFrame(FrameCommandType.CreationLobby, dto.ToJson()));
        ShowResponse(client);
    }

    public static void GetAllLobbies(ClientTest client)
    {
        client.Send(new MessageFrame(FrameCommandType.GetAllLobbies, string.Empty));
        ShowResponse(client);
    }

    private static void ShowResponse(ClientTest client)
    {
        MessageFrame frame = client.Receive();
        Console.WriteLine($"> {frame}");
        ResponseDto response = frame.Message.FromJsonToObject<ResponseDto>();
        Console.WriteLine(response.OkResult ? $"> Ok : {response.OkResult}" : $"> Ok : {response.OkResult} {response.ErrorType}");
    }
}