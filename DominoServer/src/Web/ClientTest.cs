using System.IO;
using System.Net;
using System.Net.Sockets;
using DominoCommon.com.domino.common.Scripts.ExtensionMethods;
using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;

namespace Web;

public class ClientTest
{
    private readonly TcpClient tcpClient = new();

    private readonly List<Choice> choices =
    [
        new Choice(1, "Registration", ChoiceLogic.Registration),
        new Choice(2, "Connexion", ChoiceLogic.Connexion)
    ];

    public async Task ConnectAsync(string host, int port)
    {
        IPEndPoint endpoint = new(IPAddress.Parse(host), port);
        Console.WriteLine($"ClientTest trying to connect to {host}:{port}");
        await tcpClient.ConnectAsync(endpoint);
        await using NetworkStream stream = tcpClient.GetStream();

        while (true)
        {
            ShowChoices();
            int choiceId = int.Parse(Console.ReadLine()!);
            Choice? choice = choices.FirstOrDefault(c => c.Id == choiceId);
            if (choice is null)
            {
                Console.WriteLine($"ERROR : There is no choice for id {choiceId}");
                continue;
            }

            choice.Handler(stream);
        }
    }

    private void ShowChoices()
    {
        foreach (Choice choice in choices)
        {
            Console.WriteLine($"{choice.Id} : {choice.Name}");
        }
        Console.WriteLine("Choice ?");
    }
}

public class Choice(int id, string name, Action<NetworkStream> handler)
{   
    public string Name { get; } = name;
    public int Id { get; } = id;
    public Action<NetworkStream> Handler { get; } = handler;
}

public static class ChoiceLogic
{
    public static void Registration(NetworkStream stream)
    {
        RegistrationDto dto = new()
        {
            Email = "test@test.com",
            Login = "test",
            Password = "test"
        };
        Send(stream, new MessageFrame(FrameCommandType.Registration, dto.ToJson()));
        Console.WriteLine(Receive(stream));
    }

    public static void Connexion(NetworkStream stream)
    {

    }

    private static void Send(NetworkStream stream, MessageFrame frame)
    {
        byte[] buffer = MessageFrameProcess.Encode(frame);
        stream.WriteAsync(buffer, 0, buffer.Length);
    }

    private static MessageFrame Receive(NetworkStream stream)
    {
        var buffer = new byte[MessageFrame.BufferSize];
        int _ = stream.Read(buffer, 0, MessageFrame.BufferSize);
        return MessageFrameProcess.Decode(buffer);
    }
}