using Application.Common;
using Application.Interfaces;
using Application.Messages.Commands.User;
using Application.Messages.Queries.User;

using Domain;
using Domain.Game;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Enums;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;
using DominoCommon.com.domino.common.Scripts.Networking.Frame;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.MessageFrame;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.NetworkFrame;
using DominoCommon.com.domino.common.Scripts;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Game;

namespace Infrastructure.Services.FrameHandlers;

public class ProfileFrameHandlers(IMessageDispatcher dispatcher) : BaseFrameHandlers
{
    public override void RegisterHandlers(IMessageFrameHandler handler)
    {
        handler.RegisterHandler(FrameCommandType.GetInfoProfile, GetInfoProfileCallback);
        handler.RegisterHandler(FrameCommandType.UpdateProfile, UpdateProfileCallback);
        handler.RegisterHandler(FrameCommandType.UpdatePassword, UpdatePasswordCallback);
        handler.RegisterHandler(FrameCommandType.GetOtherUserInfo, GetOtherUserInfoCallback);
        handler.RegisterHandler(FrameCommandType.GetAllHistoryGames, GetAllHistoryGamesCallback);
        handler.RegisterHandler(FrameCommandType.GetHistoryGame, GetHistoryGameCallback);
    }

    private async Task GetInfoProfileCallback(MessageFrame _, IClient client)
    {
        User user = await dispatcher.Dispatch(new GetUserInfoQuery(client));
        ResponseObjectDto<InfoProfileDto> response = DtoBuilder.GetInfoProfileDto(user);
        await client.SendAsync(new NetworkFrame(MessageFrameBuilder.ResponseFrame(response, FrameCommandType.GetInfoProfile)));
    }

    private async Task UpdateProfileCallback(MessageFrame frame, IClient client)
    {
        UpdateProfileDto dto = frame.GetObjectFromMessage<UpdateProfileDto>();
        await dispatcher.Dispatch(new UpdateUserInfoCommand
        {
            Login = dto.Login,
            Birthdate = dto.Birthdate,
            Nationality = string.IsNullOrWhiteSpace(dto.Nationality) ? null : dto.Nationality,
            Client = client
        });

        User user = await dispatcher.Dispatch(new GetUserInfoQuery(client));
        ResponseObjectDto<InfoProfileDto> response = DtoBuilder.GetInfoProfileDto(user);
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
                Nationality = user.Nationality,
                Statistic = new StatisticDto()
                {
                    NumberOfGamePlayed = user.Statistics!.NumberOfGamePlayed,
                    NumberOfGameWon = user.Statistics.NumberOfGameWon,
                    NumberOfGameLost = user.Statistics.NumberOfGameLost
                }
            }
        };
        await client.SendAsync(new NetworkFrame(MessageFrameBuilder.ResponseFrame(response, FrameCommandType.GetOtherUserInfo)));
    }

    private async Task GetAllHistoryGamesCallback(MessageFrame _, IClient client)
    {
        List<HistoryGame> historyGames = await dispatcher.Dispatch(new GetAllHistoryGamesQuery(client));
        ResponseObjectDto<AllHistoryGamesDto> response = new()
        {
            Object = new AllHistoryGamesDto
            {
                HistoryGames = historyGames.Select(h => new ShortHistoryGameDto
                {
                    Id = h.Id,
                    EndTime = h.EndTime.ToString(Constants.ShortFormatDate),
                    Ranked = h.Mode == GameMode.Ranked
                }).ToList()
            }
        };
        await client.SendAsync(new NetworkFrame(MessageFrameBuilder.ResponseFrame(response, FrameCommandType.GetAllHistoryGames)));
    }

    private async Task GetHistoryGameCallback(MessageFrame frame, IClient client)
    {
        GetHistoryGameDto dto = frame.GetObjectFromMessage<GetHistoryGameDto>();
        HistoryGame historyGame = await dispatcher.Dispatch(new GetHistoryGameQuery(dto.Id));
        ResponseObjectDto<HistoryGameDto> response = new()
        {
            Object = new HistoryGameDto
            {
                Id = historyGame.Id,
                StartTime = historyGame.StartTime.ToString(Constants.LongFormatDate),
                EndTime = historyGame.EndTime.ToString(Constants.LongFormatDate),
                Ranked = historyGame.Mode == GameMode.Ranked,
                TotalBet = historyGame.TotalBet,
                WinnerId = historyGame.WinnerId,
                GeneralTimer = historyGame.GeneralTimer,
                PlayerTurnTimer = historyGame.PlayerTurnTimer,
                Moves = historyGame.Moves.Select(m => new MoveDto
                {
                    Domino = new DominoDto
                    {
                        Side1 = m.Domino.Side1,
                        Side2 = m.Domino.Side2,
                    },
                    Row = m.Row,
                    Col = m.Col,
                    Orientation = m.Orientation,
                    PlayerId = m.PlayerId
                }).ToList(),
                Players = historyGame.Players.Select(p => new HistoryGamePlayerDto
                {
                    Id = p.Id,
                    Name = p.Login,
                    Elo = p.Score,
                    Gain = p.Gain
                }).ToList()
            }
        };
        await client.SendAsync(new NetworkFrame(MessageFrameBuilder.ResponseFrame(response, FrameCommandType.GetAllHistoryGames)));
    }
}