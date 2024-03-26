using Application.Interfaces;

using DominoCommon.com.domino.common.Scripts.ExtensionMethods;
using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;

using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class ClientManager(ILogger<ClientManager> logger, TokenManager tokenManager, IMessageFrameHandler messageFrameHandler) : IClientManager
{
    public int MaxClients { get; private set; }
    private readonly List<IClient> clients = [];

    public void ConfigureMaxClients(int maxClients)
    {
        MaxClients = maxClients;
    }

    public bool HasEnoughSpaceForAnotherClient()
    {
        return clients.Count < MaxClients;
    }

    public void HandleNewClient(IClient newClient)
    {
        clients.Add(newClient);
        Task.Factory.StartNew(async() => await HandleClientAsync(newClient), TaskCreationOptions.LongRunning);
    }

    private async Task HandleClientAsync(IClient client)
    {
        logger.LogInformation("Thread created for new client {id}", client.Id);

        await SendTokenToClient(client);

        while (client.IsConnected())
        {
            try
            {
                MessageFrame frame = await client.ReceiveAsync();
                logger.LogInformation("Message from client {id} of type {cmd}", client.Id, frame.CommandType);
                await messageFrameHandler.HandleAsync(frame, client);
            } 
            catch (Exception ex)
            {
                logger.LogError("Exception occurs for client {id} : {ex}", client.Id, ex);
                await SendErrorToClient(client, ex);
            }
        }
        clients.Remove(client);
    }

    private async Task SendTokenToClient(IClient client)
    {
        Guid guid = tokenManager.GenerateTokenForClient(client);
        MessageFrame frame = new(FrameCommandType.TokenAndIdSharing, MessageFormat.EncodeIdAndTokenInMessage(client.Id, guid));
        await client.SendAsync(frame);
    }

    private static async Task SendErrorToClient(IClient client, Exception exception)
    {
        ErrorDto dto = new()
        {
            Type = exception.GetType().ToString()
        };
        MessageFrame frame = new(FrameCommandType.Error, dto.ToJson());
        await client.SendAsync(frame);
    }
}
