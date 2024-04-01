using Application.Common;
using Application.Interfaces;
using Application.Messages.Commands.Lobby;
using Application.Messages.Commands.User;
using Application.Messages.Queries;

using DominoCommon.com.domino.common.Scripts;
using DominoCommon.com.domino.common.Scripts.ExtensionMethods;
using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Lobby;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;

namespace Infrastructure.Services;

public class MessageFrameHandlers(IMessageFrameHandler handler, IMessageDispatcher dispatcher)
{
    public void RegisterHandlers()
    {
        handler.RegisterHandler(FrameCommandType.Registration, RegistrationCallback);
        handler.RegisterHandler(FrameCommandType.Connexion, ConnexionCallback);
        handler.RegisterHandler(FrameCommandType.Deconnexion, DeconnexionCallback);
        handler.RegisterHandler(FrameCommandType.CreationLobby, CreateLobbyCallback);
        handler.RegisterHandler(FrameCommandType.JoinLobby, JoinLobbyCallback);
        handler.RegisterHandler(FrameCommandType.LeaveLobby, LeaveLobbyCallback);
        handler.RegisterHandler(FrameCommandType.GetAllLobbies, GetAllLobbiesCallback);
        handler.RegisterHandler(FrameCommandType.ReadyStateChange, ReadyStateChangeCallback);
    }

    private async Task RegistrationCallback(MessageFrame frame, IClient client)
    {
        RegistrationDto? dto = frame.GetObjectFromMessage<RegistrationDto>();
        await dispatcher.Dispatch(new CreateUserCommand
        {
            Login = dto.Login,
            Password = dto.Password,
            Email = dto.Email
        });
        await SendOkToClient(client);
    }

    private async Task ConnexionCallback(MessageFrame frame, IClient client)
    {
        LoggingDto dto = frame.GetObjectFromMessage<LoggingDto>();
        Tuple<long, Guid> tokenAndId = await dispatcher.Dispatch(new LoginUserCommand
        {
            Login = dto.Login,
            Password = dto.Password,
            Client = client
        });
        ResponseObjectDto<TokenAndIdDto> response = new()
        {
            OkResult = true,
            Object = new TokenAndIdDto()
            {
                Token = tokenAndId.Item2.ToString(),
                UserId = tokenAndId.Item1
            }
        };
        await client.SendAsync(new MessageFrame(FrameCommandType.Response, response.ToJson()));
    }

    private async Task DeconnexionCallback(MessageFrame frame, IClient client)
    {
        await dispatcher.Dispatch(new LogoutUserCommand
        {
            Client = client
        });
        await SendOkToClient(client);
    }

    private async Task CreateLobbyCallback(MessageFrame frame, IClient client)
    {
        CreateLobbyDto dto = frame.GetObjectFromMessage<CreateLobbyDto>();
        await dispatcher.Dispatch(new CreateLobbyCommand
        {
            Creator = client,
            MaxNumberOfPlayer = dto.MaxNumberOfPlayer
        });
        await SendOkToClient(client);
    }

    private async Task JoinLobbyCallback(MessageFrame frame, IClient client)
    {
        JoinLobbyDto dto = frame.GetObjectFromMessage<JoinLobbyDto>();
        await dispatcher.Dispatch(new JoinLobbyCommand
        {
            JoiningPlayer = client,
            LobbyIdToJoin = dto.LobbyIdToJoin
        });
        await SendOkToClient(client);
    }

    private async Task LeaveLobbyCallback(MessageFrame frame, IClient client)
    {
        LeaveLobbyDto dto = frame.GetObjectFromMessage<LeaveLobbyDto>();
        await dispatcher.Dispatch(new LeaveLobbyCommand
        {
            LeavingPlayer = client,
            LobbyIdToLeave = dto.LobbyIdToLeave
        });
        await SendOkToClient(client);
    }

    private async Task GetAllLobbiesCallback(MessageFrame _, IClient client)
    {
        List<Lobby> lobbies = await dispatcher.Dispatch(new GetAllLobbiesQuery());
        ResponseObjectDto<LobbiesDto> response = new()
        {
            OkResult = true,
            Object = new LobbiesDto(lobbies)
        };
        await client.SendAsync(new MessageFrame(FrameCommandType.GetAllLobbies, response.ToJson()));
    }

    private async Task ReadyStateChangeCallback(MessageFrame frame, IClient client)
    {
        ReadyStateChangeDto dto = frame.GetObjectFromMessage<ReadyStateChangeDto>();
        await dispatcher.Dispatch(new ReadyStateChangeCommand
        {
            ReadyStateChangePlayer = client,
            LobbyId = dto.LobbyId
        });
        int timer = await dispatcher.Dispatch(new GetLobbyTimerQuery
        {
            LobbyId = dto.LobbyId
        });
        ResponseObjectDto<int> response = new()
        {
            OkResult = true,
            Object = timer
        };
        List<IClient> clients = await dispatcher.Dispatch(new GetAllClientsForLobbyQuery
        {
            LobbyId = dto.LobbyId
        });
        foreach (IClient clientInLobby in clients)
        {
            await clientInLobby.SendAsync(new MessageFrame(FrameCommandType.ReadyStateChange, response.ToJson()));
        }
    }

    private static async Task SendOkToClient(IClient client)
    {
        await client.SendAsync(new MessageFrame(FrameCommandType.Response, ResponseDto.Ok().ToJson()));
    }
}