using Application.Common;
using Application.Interfaces;
using Application.Messages.Commands.User;
using Application.Messages.Queries.User;

using Domain;

using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;
using DominoCommon.com.domino.common.Scripts.Networking.Frame;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.MessageFrame;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.NetworkFrame;

namespace Infrastructure.Services.FrameHandlers;

public class ProfileFrameHandlers(IMessageDispatcher dispatcher) : BaseFrameHandlers
{
    public override void RegisterHandlers(IMessageFrameHandler handler)
    {
        handler.RegisterHandler(FrameCommandType.GetInfoProfile, GetInfoProfileCallback);
        handler.RegisterHandler(FrameCommandType.UpdateProfile, UpdateProfileCallback);
    }

    private async Task GetInfoProfileCallback(MessageFrame _, IClient client)
    {
        User user = await dispatcher.Dispatch(new GetUserInfoQuery(client));
        ResponseObjectDto<InfoProfileDto> response = new()
        {
            Object = new InfoProfileDto
            {
                Login = user.Login,
                Email = user.Email,
                Score = user.Score,
                DateSignup = user.DateSignup,
                Birthdate = user.Birthdate,
                Nationality = user.Nationality
            }
        };
        await client.SendAsync(new NetworkFrame(MessageFrameBuilder.ResponseFrame(response, FrameCommandType.GetInfoProfile)));
    }

    private async Task UpdateProfileCallback(MessageFrame frame, IClient client)
    {
        UpdateProfileDto dto = frame.GetObjectFromMessage<UpdateProfileDto>();
        User user = await dispatcher.Dispatch(new UpdateUserInfoCommand
        {
            Pseudo = dto.Pseudo,
            Birthdate = dto.Birthdate,
            Nationality = dto.Nationality,
            Client = client
        });

        ResponseObjectDto<InfoProfileDto> response = new()
        {
            Object = new InfoProfileDto
            {
                Login = user.Login,
                Email = user.Email,
                Score = user.Score,
                DateSignup = user.DateSignup,
                Birthdate = user.Birthdate,
                Nationality = user.Nationality
            }
        };
        await client.SendAsync(new NetworkFrame(MessageFrameBuilder.ResponseFrame(response, FrameCommandType.GetInfoProfile)));
    }
}