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
        handler.RegisterHandler(FrameCommandType.UpdatePassword, UpdatePasswordCallback);
        handler.RegisterHandler(FrameCommandType.GetOtherUserInfo, GetOtherUserInfoCallback);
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
                Nationality = user.Nationality,
                Statistic = new StatisticDto
                {
                    NumberOfGamePlayed = user.NumberOfGamePlayed
                }
            }
        };
        await client.SendAsync(new NetworkFrame(MessageFrameBuilder.ResponseFrame(response, FrameCommandType.GetInfoProfile)));
    }

    private async Task UpdateProfileCallback(MessageFrame frame, IClient client)
    {
        UpdateProfileDto dto = frame.GetObjectFromMessage<UpdateProfileDto>();
        User user = await dispatcher.Dispatch(new UpdateUserInfoCommand
        {
            Pseudo = dto.Login,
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
                Nationality = user.Nationality,
                Statistic = new StatisticDto
                {
                    NumberOfGamePlayed = user.NumberOfGamePlayed
                }
            }
        };
        await client.SendAsync(new NetworkFrame(MessageFrameBuilder.ResponseFrame(response, FrameCommandType.GetInfoProfile)));
    }

    private async Task UpdatePasswordCallback(MessageFrame frame, IClient client)
    {
        PasswordChangeDto dto = frame.GetObjectFromMessage<PasswordChangeDto>();
        await dispatcher.Dispatch(new UpdateUserPasswordCommand
        {
            ActualPassword = dto.ActualPassword,
            NewPassword = dto.NewPassword,
            Client = client
        });
        await SendOkToClient(client, FrameCommandType.UpdatePassword);
    }

    private async Task GetOtherUserInfoCallback(MessageFrame frame, IClient client)
    {
        GetOtherUserInfoDto dto = frame.GetObjectFromMessage<GetOtherUserInfoDto>();
        User user = await dispatcher.Dispatch(new GetUserInfoByLoginQuery(dto.Login));
        ResponseObjectDto<OtherUserInfoDto> response = new()
        {
            Object = new OtherUserInfoDto
            {
                Login = user.Login,
                Score = user.Score,
                Nationality = user.Nationality
            }
        };
        await client.SendAsync(new NetworkFrame(MessageFrameBuilder.ResponseFrame(response, FrameCommandType.GetOtherUserInfo)));
    }
}