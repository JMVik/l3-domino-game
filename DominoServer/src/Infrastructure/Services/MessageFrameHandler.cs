using Application.Interfaces;

using DominoCommon.com.domino.common.Scripts.Networking;

using Infrastructure.Exceptions;

namespace Infrastructure.Services;

public class MessageFrameHandler : IMessageFrameHandler
{
    private readonly Dictionary<FrameCommandType, Func<MessageFrame, IClient, Task>> handlers = [];

    public void RegisterHandler(FrameCommandType commandType, Func<MessageFrame, IClient, Task> handler)
    {
        if (!handlers.TryAdd(commandType, handler))
        {
            throw new CommandTypeAlreadyHandleException($"The command type {commandType} has already an handler");
        }
    }

    public async Task HandleAsync(MessageFrame frame, IClient client)
    {
        // Vérifier le guid ici ?
        if (!handlers.TryGetValue(frame.CommandType, out Func<MessageFrame, IClient, Task>? handler))
        {
            throw new CommandTypeNotHandledException($"The command type {frame.CommandType} doesn't have an handler");
        }
        await handler(frame, client);
    }
}
