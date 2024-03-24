using Application.Commands;
using Application.Common;
using Application.Interfaces;

using DominoCommon.com.domino.common.Scripts.ExtensionMethods;
using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;

using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class MessageFrameHandlers(IMessageFrameHandler handler, IMessageDispatcher dispatcher, ILogger<MessageFrameHandlers> logger)
{
    public void RegisterHandlers()
    {
        handler.RegisterHandler(FrameCommandType.Registration, RegistrationCallback);
    }

    private async Task RegistrationCallback(MessageFrame frame, IClient client)
    {
        try
        {
            RegistrationDto dto = frame.Message.FromBase64ToObject<RegistrationDto>();
            await dispatcher.Dispatch(new CreateUserCommand
            {
                Login = dto.Login,
                Password = dto.Password,
                Email = dto.Email
            });
        }
        catch (Exception ex)
        {
            logger.LogError("Error with client {id} while registrating : {ex}", client.Id, ex);
        }
    }
}