using Application.Common;
using Application.Interfaces;
using Application.Messages.Commands;
using Application.Messages.Commands.Game;
using Application.Messages.Commands.Lobby;
using Application.Messages.Commands.User;
using Application.Messages.Queries;

using Domain;

using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Chat;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Lobby;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;

using Timer = Domain.Timer;

namespace Infrastructure.Services;

public class MessageFrameHandlers(IMessageFrameHandler handler, IMessageDispatcher dispatcher)
{
    public void RegisterHandlers()
    {
        // Connection
        handler.RegisterHandler(FrameCommandType.Registration, RegistrationCallback, needToBeLoggedIn: false);
        handler.RegisterHandler(FrameCommandType.Connection, ConnexionCallback, needToBeLoggedIn: false);
        handler.RegisterHandler(FrameCommandType.Disconnection, DeconnexionCallback);

        // Lobby
        handler.RegisterHandler(FrameCommandType.CreationLobby, CreateLobbyCallback);
        handler.RegisterHandler(FrameCommandType.JoinLobby, JoinLobbyCallback);
        handler.RegisterHandler(FrameCommandType.LeaveLobby, LeaveLobbyCallback);
        handler.RegisterHandler(FrameCommandType.GetAllLobbies, GetAllLobbiesCallback);
        handler.RegisterHandler(FrameCommandType.ReadyLobbyStateChange, ReadyLobbyStateChangeCallback);

        // Chat
        handler.RegisterHandler(FrameCommandType.JoinGlobalChat, JoinGlobalChatCallback);
        handler.RegisterHandler(FrameCommandType.SendChatMessage, SendChatMessageCallback);

        // Profile
        handler.RegisterHandler(FrameCommandType.GetInfoProfile, GetInfoProfileCallback);
        handler.RegisterHandler(FrameCommandType.UpdateProfile, UpdateProfileCallback);

        // Game
        handler.RegisterHandler(FrameCommandType.ReadyInGame, ReadyInGameCallback);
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
        await SendOkToClient(client, FrameCommandType.Registration);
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
        ResponseObjectDto<ConnectionResponseDto> response = new()
        {
            Object = new ConnectionResponseDto
            {
                User = userAndGuid.Item1,
                Token = userAndGuid.Item2.ToString()
            }
        };
        await client.SendAsync(MessageFrameHelper.ResponseFrame(response, FrameCommandType.Connection));
    }

    private async Task DeconnexionCallback(MessageFrame frame, IClient client)
    {
        await dispatcher.Dispatch(new LogoutUserCommand(client));
        await SendOkToClient(client, FrameCommandType.Disconnection);
    }

    private async Task CreateLobbyCallback(MessageFrame frame, IClient client)
    {
        CreateLobbyDto dto = frame.GetObjectFromMessage<CreateLobbyDto>();
        Lobby lobby = await dispatcher.Dispatch(new CreateLobbyCommand
        {
            Creator = client,
            LobbyPublic = dto.Public,
            MaxNumberOfPlayer = dto.MaxNumberOfPlayer,
            Name = dto.Name
        });
        ResponseObjectDto<LobbyDto> response = new()
        {
            Object = new LobbyDto
            {
                Creator = lobby.Creator.Login,
                Id = lobby.Id,
                MaxNumberOfPlayer = lobby.MaxNumberOfPlayer,
                Name = lobby.Name,
                NumberOfPlayer = lobby.PlayersInLobby.Count,
                IsPublic = lobby.IsPublic
            }
        };
        await client.SendAsync(MessageFrameHelper.ResponseFrame(response, FrameCommandType.CreationLobby));
    }

    private async Task JoinLobbyCallback(MessageFrame frame, IClient client)
    {
        JoinLobbyDto dto = frame.GetObjectFromMessage<JoinLobbyDto>();
        await dispatcher.Dispatch(new JoinLobbyCommand(client, dto.LobbyIdToJoin));
        await SendOkToClient(client, FrameCommandType.JoinLobby);
        // TODO: envoyer info aux clients
    }

    private async Task LeaveLobbyCallback(MessageFrame _, IClient client)
    {
        await dispatcher.Dispatch(new LeaveLobbyCommand(client));
        await SendOkToClient(client, FrameCommandType.LeaveLobby);
        // TODO: envoyer info aux clients
    }

    private async Task GetAllLobbiesCallback(MessageFrame _, IClient client)
    {
        List<Lobby> lobbies = await dispatcher.Dispatch(new GetAllLobbiesQuery());
        ResponseObjectDto<LobbiesDto> response = new()
        {
            Object = new LobbiesDto
            {
                Lobbies = lobbies.Select(l => new LobbyDto
                {
                    Creator = l.Creator.Login,
                    Id = l.Id,
                    MaxNumberOfPlayer = l.MaxNumberOfPlayer,
                    NumberOfPlayer = l.PlayersInLobby.Count,
                    Name = l.Name,
                    IsPublic = l.IsPublic
                }).ToList()
            }
        };
        await client.SendAsync(MessageFrameHelper.ResponseFrame(response, FrameCommandType.GetAllLobbies));
    }

    private async Task ReadyLobbyStateChangeCallback(MessageFrame frame, IClient client)
    {
        int lobbyId = await dispatcher.Dispatch(new ReadyStateChangeCommand(client));
        await SendOkToClient(client, FrameCommandType.ReadyLobbyStateChange);

        Timer timer = await dispatcher.Dispatch(new GetLobbyTimerQuery(lobbyId));
        List<IClient> clients = await dispatcher.Dispatch(new GetAllClientsForLobbyQuery(lobbyId));

        foreach (IClient clientInLobby in clients)
        {
            await clientInLobby.SendAsync(MessageFrameHelper.LobbyTimerUpdatedFrame(new TimerDto
            {
                Duration = timer.Duration,
                HasStarted = timer.HasStarted
            }));
        }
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
            }
        };
        await client.SendAsync(MessageFrameHelper.ResponseFrame(response, FrameCommandType.GetInfoProfile));
    }

    private async Task JoinGlobalChatCallback(MessageFrame _, IClient client)
    {
        await dispatcher.Dispatch(new JoinGlobalChatCommand(client));
        await SendOkToClient(client, FrameCommandType.JoinGlobalChat);
    }

    private async Task SendChatMessageCallback(MessageFrame frame, IClient client)
    {
        SendChatMessageDto dto = frame.GetObjectFromMessage<SendChatMessageDto>();
        List<IClient> clients = await dispatcher.Dispatch(new GetAllClientsForChatQuery(dto.ChatId));
        ReceiveChatMessageDto dtoToSend = new()
        {
            ChatId = dto.ChatId,
            Message = dto.Message,
            Sender = client.User!.Login
        };
        foreach (IClient clientToSend in clients)
        {
            if (clientToSend.Id == client.Id) continue;
            await clientToSend.SendAsync(MessageFrameHelper.ReceiveMessageFrame(dtoToSend));
        }
    }

    private async Task UpdateProfileCallback(MessageFrame frame, IClient client)
    {
        UpdateProfileDto dto = frame.GetObjectFromMessage<UpdateProfileDto>();
        await dispatcher.Dispatch(new UpdateUserInfoCommand
        {
            Pseudo = dto.Pseudo,
            Email = dto.Email,
            Client = client
        });
        await SendOkToClient(client, FrameCommandType.UpdateProfile);
    }

    private async Task ReadyInGameCallback(MessageFrame frame, IClient client)
    {
        int gameId = await dispatcher.Dispatch(new PlayerReadyInGameCommand(client));
        await SendOkToClient(client, FrameCommandType.ReadyInGame);

        Timer timer = await dispatcher.Dispatch(new GetStartTimerOfGameQuery(gameId));

        if (!timer.HasStarted)
        {
            return;
        }

        List<IClient> clientsInGame = await dispatcher.Dispatch(new GetAllClientsForGameQuery(gameId));
        foreach (IClient clientInGame in clientsInGame)
        {
            await clientInGame.SendAsync(MessageFrameHelper.GameStartingTimerFrame(new TimerDto
            {
                HasStarted = timer.HasStarted,
                Duration = timer.Duration
            }));
        }
    }

    private static async Task SendOkToClient(IClient client, FrameCommandType subCommandType)
    {
        await client.SendAsync(MessageFrameHelper.ResponseFrame(ResponseDto.Ok(), subCommandType));
    }
}