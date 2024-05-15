using Application.Common;
using Application.Interfaces;
using Application.Messages.Commands.User;

using Domain;

using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;
using DominoCommon.com.domino.common.Scripts.Networking.Frame;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.MessageFrame;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.NetworkFrame;

using Infrastructure.Services.Managers;

namespace Infrastructure.Services.FrameHandlers;

public class LoggingFrameHandlers(IMessageDispatcher dispatcher, ClientDisconnectionManager disconnectionManager) : BaseFrameHandlers
{
    public override void RegisterHandlers(IMessageFrameHandler handler)
    {
        handler.RegisterHandler(FrameCommandType.Registration, RegistrationCallback, needToBeLoggedIn: false);
        handler.RegisterHandler(FrameCommandType.Connection, ConnexionCallback, needToBeLoggedIn: false);
        handler.RegisterHandler(FrameCommandType.Disconnection, DeconnexionCallback);
    }

    private async Task RegistrationCallback(MessageFrame frame, IClient client)
    {
        RegistrationDto dto = frame.GetObjectFromMessage<RegistrationDto>();
        await dispatcher.Dispatch(new CreateUserCommand
        {
            Login = dto.Login,
            Password = dto.Password,
            Email = dto.Email
        });
        await SendOkToClient(client, frame.CommandType);
    }

    private async Task ConnexionCallback(MessageFrame frame, IClient client)
    {
        LoggingDto dto = frame.GetObjectFromMessage<LoggingDto>();
        Tuple<User, Guid> userAndGuid = await dispatcher.Dispatch(new LoginUserCommand
        {
            Login = dto.Login,
            Password = dto.Password,
            Client = client
        });
        ResponseObjectDto<ConnectionResponseDto> response = DtoBuilder.GetConnectionResponseDto(userAndGuid);
        await client.SendAsync(new NetworkFrame(MessageFrameBuilder.ResponseFrame(response, FrameCommandType.Connection)));
    }

    private async Task DeconnexionCallback(MessageFrame frame, IClient client)
    {
        await disconnectionManager.ProcessDisconnection(await dispatcher.Dispatch(new LogoutUserCommand(client)));
        await SendOkToClient(client, frame.CommandType);
    }
}