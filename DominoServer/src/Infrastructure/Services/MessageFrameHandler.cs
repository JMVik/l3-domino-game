using Application.Exceptions;
using Application.Exceptions.Connection;
using Application.Interfaces;

using DominoCommon.com.domino.common.Scripts.ExtensionMethods;
using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;

using Infrastructure.Exceptions;
using Infrastructure.ExtensionMethods;

using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class MessageFrameHandler(ILogger<MessageFrameHandler> logger) : IMessageFrameHandler
{
    private readonly Dictionary<FrameCommandType, Func<MessageFrame, IClient, Task>> handlers = [];
    private readonly Dictionary<FrameCommandType, bool> commandTypesNeedToBeLoggedIn = [];

    // TODO: ajouter ici la possibilité de config si oui ou non la command type doit être logged in
    public void RegisterHandler(FrameCommandType commandType, Func<MessageFrame, IClient, Task> handler, bool needToBeLoggedIn = true)
    {
        if (!handlers.TryAdd(commandType, handler) || !commandTypesNeedToBeLoggedIn.TryAdd(commandType, needToBeLoggedIn))
        {
            throw new CommandTypeAlreadyHandleException($"The command type {commandType} has already an handler");
        }
    }

    public async Task HandleAsync(MessageFrame frame, IClient client)
    {
        //TODO: Vérifier le guid ici ?
        if (!handlers.TryGetValue(frame.CommandType, out Func<MessageFrame, IClient, Task>? handler))
        {
            throw new CommandTypeNotHandledException($"The command type {frame.CommandType} doesn't have an handler");
        }

        try
        {
            if (commandTypesNeedToBeLoggedIn[frame.CommandType] && !client.IsLoggedIn)
            {
                throw new ClientNotLoggedInException($"Client is not logged in for the command type {frame.CommandType}");
            }
            await handler(frame, client);
        }
        catch (BaseApplicationException exception)
        {
            logger.LogError("Error with client {id} : {ex}", client.Id, exception);
            await SendErrorToClient(client, exception);
        } 
    }

    private static async Task SendErrorToClient(IClient client, Exception exception)
    {
        ResponseDto dto = new()
        {
            OkResult = false,
            ErrorType = exception.ToErrorType()
        };
        MessageFrame frame = new(FrameCommandType.Response, dto.ToJson());
        await client.SendAsync(frame);
    }
}
