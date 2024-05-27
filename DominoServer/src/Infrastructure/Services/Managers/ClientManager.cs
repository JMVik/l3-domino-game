using Application.Common;
using Application.Interfaces;
using Application.Interfaces.Managers;
using Application.Messages.Commands.User;
using DominoCommon.com.domino.common.Scripts.Networking.Frame;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.MessageFrame;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.NetworkFrame;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Text;

namespace Infrastructure.Services.Managers;

public class ClientManager(IServiceScopeFactory serviceScopeFactory) : IClientManager
{
    public int MaxClients { get; private set; }
    private readonly List<IClient> clients = [];

    public void ConfigureMaxClients(int maxClients)
    {
        MaxClients = maxClients;
    }

    public bool HasEnoughSpaceForAnotherClient()
    {
        lock (clients)
        {
            return clients.Count < MaxClients;
        }
    }

    public void HandleNewClient(IClient newClient)
    {
        lock (clients)
        {
            clients.Add(newClient);
        }
        Task.Factory.StartNew(async() => await HandleClientAsync(newClient), TaskCreationOptions.LongRunning);
    }

    public List<IClient> GetAllLoggedInClients()
    {
        lock (clients)
        {
            return clients.Where(c => c.IsLoggedIn).ToList();
        }
    }

    public List<IClient> GetAllClients()
    {
        lock (clients)
        {
            return clients;
        }
    }

    private async Task HandleClientAsync(IClient client)
    {
        using IServiceScope scopeClient = serviceScopeFactory.CreateScope();
        ILogger<ClientManager> logger = scopeClient.ServiceProvider.GetRequiredService<ILogger<ClientManager>>();
        IMessageDispatcher dispatcher = scopeClient.ServiceProvider.GetRequiredService<IMessageDispatcher>();
        ClientDisconnectionManager clientDisconnectionManager = scopeClient.ServiceProvider.GetRequiredService<ClientDisconnectionManager>();

        logger.LogInformation("Thread created for new client {id}", client.Id);

        while (client.IsConnected())
        {
            try
            {
                using IServiceScope scopeLocal = serviceScopeFactory.CreateScope();
                IMessageFrameHandler messageFrameHandlerLocal = scopeLocal.ServiceProvider.GetRequiredService<IMessageFrameHandler>();
                scopeLocal.ServiceProvider.GetRequiredService<MessageFrameHandlers>().RegisterHandlers();

                NetworkFrame networkFrame = await client.ReceiveAsync();
                if (!string.IsNullOrWhiteSpace(networkFrame.WebSocketKey))
                {
                    await SendWebSocketHandshake(client, networkFrame);
                    continue;
                }

                // It is possible that when the client forcibly disconnects, it sends few bytes which are not valid for a frame.
                // Comparing the NumberOfFrame with 0 helps us to determine whether this is the case.
                //if (networkFrame.NumberOfFrames == 0)
                //{
                //    client.CloseConnection();
                //    break;
                //}

                foreach (MessageFrame messageFrame in networkFrame.Frames)
                {
                    logger.LogInformation("Message from client {id} of type {cmd}", client.Id, messageFrame.CommandType);
                    if (messageFrame.CommandType == FrameCommandType.None || (int)messageFrame.CommandType > Enum.GetValues<FrameCommandType>().Length)
                    {
                        continue;
                    }
                    await messageFrameHandlerLocal.HandleAsync(messageFrame, client);
                }
            }
            catch (IOException ex)
            {
                logger.LogError("IOException occurs for client {id} : {ex}", client.Id, ex);
                break;
            }
            catch (Exception ex)
            {
                logger.LogError("Uncatched exception occurs for client {id} : {ex}", client.Id, ex);
            }
        }

        await clientDisconnectionManager.ProcessDisconnection(await dispatcher.Dispatch(new LogoutUserCommand(client)));

        lock (clients)
        {
            clients.Remove(client);
        }
        logger.LogInformation("Client {id} removed from clients", client.Id);
    }

    private static async Task SendWebSocketHandshake(IClient client, NetworkFrame networkFrame)
    {
        const string eol = "\r\n"; // HTTP/1.1 defines the sequence CR LF as the end-of-line marker

        byte[] response = Encoding.UTF8.GetBytes("HTTP/1.1 101 Switching Protocols" + eol
            + "Connection: Upgrade" + eol
            + "Upgrade: websocket" + eol
            + "Sec-WebSocket-Accept: " + Convert.ToBase64String(
                System.Security.Cryptography.SHA1.Create().ComputeHash(
                    Encoding.UTF8.GetBytes(networkFrame.WebSocketKey + "258EAFA5-E914-47DA-95CA-C5AB0DC85B11"
                    )
                )
            ) + eol
            + eol);
        client.IsWebSocket = true;
        await client.SendAsync(response);
    }
}
