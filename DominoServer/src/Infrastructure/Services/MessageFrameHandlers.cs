using Application.Common;
using Application.Interfaces;
using Application.Messages.Commands.Chat;
using Application.Messages.Commands.Friends;
using Application.Messages.Commands.Game;
using Application.Messages.Commands.Lobby;
using Application.Messages.Commands.User;
using Application.Messages.Queries.Chat;
using Application.Messages.Queries.Friends;
using Application.Messages.Queries.Game;
using Application.Messages.Queries.Lobby;
using Application.Messages.Queries.User;

using Domain;
using Domain.Game;

using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Chat;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Friends;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Game;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Lobby;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;
using DominoCommon.com.domino.common.Scripts.Networking.Frame;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.MessageFrame;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.NetworkFrame;
using Infrastructure.Services.Managers;
using Timer = Domain.Timer;

namespace Infrastructure.Services;

public class MessageFrameHandlers(IMessageFrameHandler handler, IMessageDispatcher dispatcher, ClientDisconnectionManager disconnectionManager)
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
        handler.RegisterHandler(FrameCommandType.ReadyLobbyStateChanged, ReadyLobbyStateChangeCallback);
        handler.RegisterHandler(FrameCommandType.JoinRanked, JoinRankedCallback);

        // Chat
        handler.RegisterHandler(FrameCommandType.JoinGlobalChat, JoinGlobalChatCallback);
        handler.RegisterHandler(FrameCommandType.SendChatMessage, SendChatMessageCallback);
        handler.RegisterHandler(FrameCommandType.LeaveGlobalChat, LeaveGlobalChatCallback);

        // Profile
        handler.RegisterHandler(FrameCommandType.GetInfoProfile, GetInfoProfileCallback);
        handler.RegisterHandler(FrameCommandType.UpdateProfile, UpdateProfileCallback);

        // Game
        handler.RegisterHandler(FrameCommandType.ReadyInGame, ReadyInGameCallback);
        handler.RegisterHandler(FrameCommandType.PlayerPlays, PlayerPlaysCallback);

        // Friend 
        handler.RegisterHandler(FrameCommandType.SendFriendRequest, SendFriendRequestCallback);
        handler.RegisterHandler(FrameCommandType.AcceptFriendRequest, AcceptFriendRequestCallback);
        handler.RegisterHandler(FrameCommandType.DeclineFriendRequest, DeclineFriendRequestCallback);
        handler.RegisterHandler(FrameCommandType.GetAllFriendRequests, GetAllFriendRequestsCallback);
        handler.RegisterHandler(FrameCommandType.RemoveFriend, RemoveFriendCallback);
        handler.RegisterHandler(FrameCommandType.GetAllFriends, GetAllFriendsCallback);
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
        ResponseObjectDto<LobbyDto> response = DtoBuilder.GetLobbyDto(lobby);
        await client.SendAsync(new NetworkFrame(MessageFrameBuilder.ResponseFrame(response, FrameCommandType.CreationLobby)));
    }

    private async Task JoinLobbyCallback(MessageFrame frame, IClient client)
    {
        JoinLobbyDto dto = frame.GetObjectFromMessage<JoinLobbyDto>();
        Lobby lobby = await dispatcher.Dispatch(new JoinLobbyCommand(client, dto.LobbyIdToJoin));

        PlayerDto playerDto = DtoBuilder.GetPlayerDto(client.User!);
        ResponseObjectDto<LobbyDto> response = DtoBuilder.GetLobbyDto(lobby);

        List<MessageFrame> messageFramesToClientWhoJoined = [MessageFrameBuilder.ResponseFrame(response, FrameCommandType.JoinLobby)];
        List<MessageFrame> messageFramesToAllClientsExceptTheClientWhoJoined = [MessageFrameBuilder.PlayerJoinedLobbyFrame(playerDto)];
        if (lobby.Timer.HasStarted)
        {
            messageFramesToClientWhoJoined.Add(MessageFrameBuilder.LobbyTimerUpdatedFrame(DtoBuilder.GetTimerDto(lobby.Timer)));
            messageFramesToAllClientsExceptTheClientWhoJoined.Add(MessageFrameBuilder.LobbyTimerUpdatedFrame(DtoBuilder.GetTimerDto(lobby.Timer)));
            foreach (LobbyPlayer player in lobby.PlayersInLobby.Where(p => p.IsReady))
            {
                messageFramesToClientWhoJoined.Add(MessageFrameBuilder.PlayerReadyChangedFrame(DtoBuilder.GetPlayerReadyDto(player, lobby)));
            }
        }

        await client.SendAsync(new NetworkFrame(messageFramesToClientWhoJoined));

        List<IClient> clients = await dispatcher.Dispatch(new GetAllClientsForLobbyQuery(dto.LobbyIdToJoin));
        foreach (IClient clientInLobby in clients)
        {
            if (clientInLobby.Id == client.Id) continue; // We do not send to the user who joined the lobby
            await clientInLobby.SendAsync(new NetworkFrame(messageFramesToAllClientsExceptTheClientWhoJoined));
        }
    }

    private async Task LeaveLobbyCallback(MessageFrame _, IClient client)
    {
        Lobby? lobby = await dispatcher.Dispatch(new LeaveLobbyCommand(client));
        await SendOkToClient(client, FrameCommandType.LeaveLobby);

        if (lobby is null) return; // The lobby has been deleted

        PlayerDto playerLeftDto = DtoBuilder.GetPlayerDto(client.User!);
        PlayerDto newPlayerCreator = DtoBuilder.GetPlayerDto(lobby.Creator);
        List<IClient> clients = await dispatcher.Dispatch(new GetAllClientsForLobbyQuery(lobby.Id));
        foreach (IClient clientInLobby in clients)
        {
            if (clientInLobby.Id == client.Id) continue; // We do not send to the user who left the lobby
            await clientInLobby.SendAsync(new NetworkFrame([
                MessageFrameBuilder.PlayerLeftLobbyFrame(playerLeftDto),
                MessageFrameBuilder.LobbyCreatorChangedFrame(newPlayerCreator)
            ]));
        }
    }

    private async Task GetAllLobbiesCallback(MessageFrame _, IClient client)
    {
        List<Lobby> lobbies = await dispatcher.Dispatch(new GetAllLobbiesQuery());
        ResponseObjectDto<LobbiesInfoDto> response = DtoBuilder.GetLobbiesInfoDto(lobbies);
        await client.SendAsync(new NetworkFrame(MessageFrameBuilder.ResponseFrame(response, FrameCommandType.GetAllLobbies)));
    }

    private async Task ReadyLobbyStateChangeCallback(MessageFrame _, IClient client)
    {
        Lobby lobby = await dispatcher.Dispatch(new ReadyStateChangeCommand(client));
        PlayerReadyDto playerReadyDto = DtoBuilder.GetPlayerReadyDto(client.User!, lobby);
        TimerDto timerDto = DtoBuilder.GetTimerDto(lobby.Timer);
        List<IClient> clients = await dispatcher.Dispatch(new GetAllClientsForLobbyQuery(lobby.Id));
        await client.SendAsync(new NetworkFrame([
            MessageFrameBuilder.ResponseFrame(ResponseDto.Ok(), FrameCommandType.ReadyLobbyStateChanged),
            MessageFrameBuilder.PlayerReadyChangedFrame(playerReadyDto),
            MessageFrameBuilder.LobbyTimerUpdatedFrame(timerDto)
        ]));

        foreach (IClient clientInLobby in clients)
        {
            if (clientInLobby.Id == client.Id) continue;
            await clientInLobby.SendAsync(new NetworkFrame([
                MessageFrameBuilder.PlayerReadyChangedFrame(playerReadyDto),
                MessageFrameBuilder.LobbyTimerUpdatedFrame(timerDto)
            ]));
        }
    }

    private async Task JoinRankedCallback(MessageFrame _, IClient client)
    {
        Lobby lobby = await dispatcher.Dispatch(new JoinRankedCommand(client));

        if (lobby.Creator.Id == client.User!.Id)
        {
            ResponseObjectDto<LobbyDto> response = DtoBuilder.GetLobbyDto(lobby);
            await client.SendAsync(new NetworkFrame(MessageFrameBuilder.ResponseFrame(response, FrameCommandType.CreationLobby)));
        }
        else
        {
            PlayerDto playerDto = DtoBuilder.GetPlayerDto(client.User!);
            ResponseObjectDto<LobbyDto> response = DtoBuilder.GetLobbyDto(lobby);

            List<MessageFrame> messageFramesToClientWhoJoined = [MessageFrameBuilder.ResponseFrame(response, FrameCommandType.JoinLobby)];
            List<MessageFrame> messageFramesToAllClientsExceptTheClientWhoJoined = [MessageFrameBuilder.PlayerJoinedLobbyFrame(playerDto)];
            if (lobby.Timer.HasStarted)
            {
                messageFramesToClientWhoJoined.Add(MessageFrameBuilder.LobbyTimerUpdatedFrame(DtoBuilder.GetTimerDto(lobby.Timer)));
                messageFramesToAllClientsExceptTheClientWhoJoined.Add(MessageFrameBuilder.LobbyTimerUpdatedFrame(DtoBuilder.GetTimerDto(lobby.Timer)));
                foreach (LobbyPlayer player in lobby.PlayersInLobby.Where(p => p.IsReady))
                {
                    messageFramesToClientWhoJoined.Add(MessageFrameBuilder.PlayerReadyChangedFrame(DtoBuilder.GetPlayerReadyDto(player, lobby)));
                }
            }

            await client.SendAsync(new NetworkFrame(messageFramesToClientWhoJoined));

            List<IClient> clients = await dispatcher.Dispatch(new GetAllClientsForLobbyQuery(lobby.Id));
            foreach (IClient clientInLobby in clients)
            {
                if (clientInLobby.Id == client.Id) continue; // We do not send to the user who joined the lobby
                await clientInLobby.SendAsync(new NetworkFrame(messageFramesToAllClientsExceptTheClientWhoJoined));
            }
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
        await client.SendAsync(new NetworkFrame(MessageFrameBuilder.ResponseFrame(response, FrameCommandType.GetInfoProfile)));
    }

    private async Task JoinGlobalChatCallback(MessageFrame frame, IClient client)
    {
        await dispatcher.Dispatch(new JoinGlobalChatCommand(client));
        await SendOkToClient(client, frame.CommandType);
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
            if (clientToSend.Id == client.Id) continue; // We don't send message to the client who sends it
            await clientToSend.SendAsync(new NetworkFrame(MessageFrameBuilder.ReceiveMessageFrame(dtoToSend)));
        }
    }

    private async Task LeaveGlobalChatCallback(MessageFrame frame, IClient client)
    {
        await dispatcher.Dispatch(new LeaveGlobalChatCommand(client));
        await SendOkToClient(client, frame.CommandType);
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
        await SendOkToClient(client, frame.CommandType);
    }

    private async Task ReadyInGameCallback(MessageFrame frame, IClient client)
    {
        int gameId = await dispatcher.Dispatch(new PlayerReadyInGameCommand(client));
        await SendOkToClient(client, FrameCommandType.ReadyInGame);

        Timer timer = await dispatcher.Dispatch(new GetStartTimerOfGameQuery(gameId));

        if (!timer.HasStarted) return;

        TimerDto timerDto = DtoBuilder.GetTimerDto(timer);
        List<IClient> clientsInGame = await dispatcher.Dispatch(new GetAllClientsForGameQuery(gameId));
        foreach (IClient clientInGame in clientsInGame)
        {
            await clientInGame.SendAsync(new NetworkFrame(MessageFrameBuilder.GameStartingTimerFrame(timerDto)));
        }
    }

    private async Task PlayerPlaysCallback(MessageFrame frame, IClient client)
    {
        Game game = await dispatcher.Dispatch(new GetGameForPlayerQuery(client));

        PlayerPlayDto dto = frame.GetObjectFromMessage<PlayerPlayDto>();

        GameAction gameAction = await dispatcher.Dispatch(new NextGameActionCommand
        {
            GameId = game.Id,
            ActionType = dto.PlayActionType,
            Move = (dto.PlayActionType == PlayActionType.PlaceDomino) ? dto.Moves : null
        });

        await SendOkToClient(client, FrameCommandType.PlayerPlays);

        List<IClient> clientsInGame = await dispatcher.Dispatch(new GetAllClientsForGameQuery(game.Id));

        if (dto.PlayActionType == PlayActionType.PlaceDomino)
        {
            await SendPlayerPlaceDomino(game.Id, dto, clientsInGame);
        }
        else if (dto.PlayActionType == PlayActionType.Draw)
        {
            await SendPlayerDrawDomino(game.Id, gameAction, dto, clientsInGame);
        }

        if (gameAction.Type == GameActionType.EndGame)
        {
            await SendEndGame(game.Id, clientsInGame);
        }
        else if (gameAction.Type == GameActionType.NextPlayerBlocked)
        {
            while (gameAction.Type != GameActionType.EndGame && gameAction.Type != GameActionType.NextPlayerCanPlay)
            {
                await Task.Delay(2000);
                PlayerPlayDto dtoNextPlayer = DtoBuilder.GetPlayerPlayDto(game.PlayerPlaying.Id, PlayActionType.Draw);
                gameAction = await dispatcher.Dispatch(new NextGameActionCommand
                {
                    ActionType = PlayActionType.Draw,
                    GameId = game.Id
                });
                await SendPlayerDrawDomino(game.Id, gameAction, dtoNextPlayer, clientsInGame);
            }
            if (gameAction.Type == GameActionType.EndGame)
            {
                await SendEndGame(game.Id, clientsInGame);
            }
            else if (gameAction.Type == GameActionType.NextPlayerCanPlay)
            {
                await SendPlayerPossibleMoves(clientsInGame);
            }
        }
        else if (gameAction.Type == GameActionType.NextPlayerCanPlay)
        {
            await SendPlayerPossibleMoves(clientsInGame);
        }
    }

    private async Task SendPlayerPlaceDomino(int gameId, PlayerPlayDto dto, List<IClient> clientsInGame)
    {
        Game game = await dispatcher.Dispatch(new GameChangeTurnTimerCommand(gameId, timerExpired: false));

        Timer timerPerTurn = await dispatcher.Dispatch(new GetPlayerTurnTimerQuery(gameId));

        Dictionary<long, int> numberOfDomino = await dispatcher.Dispatch(new GameGetNumberOfDominoQuery(game.Id));
        NumberOfDominoPerPlayerDto dtoNumberDomino = DtoBuilder.GetNumberOfDominoPerPlayerDto(numberOfDomino);

        foreach (IClient clientInGame in clientsInGame)
        {
            await clientInGame.SendAsync(new NetworkFrame([
                MessageFrameBuilder.PlayerPlaysFrame(dto),
                    MessageFrameBuilder.ChangePlayerTurnFrame(DtoBuilder.GetPlayerTurnDto(game.PlayerPlaying.Id, DtoBuilder.GetTimerDto(timerPerTurn))),
                    MessageFrameBuilder.NumberOfDominoPerPlayerFrame(dtoNumberDomino)
            ]));
        }
    }

    private async Task SendPlayerDrawDomino(int gameId, GameAction gameAction, PlayerPlayDto dto, List<IClient> clientsInGame)
    {
        PlayerPlayDto dtoPlayerPlaying = DtoBuilder.CopyPlayerPlayDto(dto);
        Game game = await dispatcher.Dispatch(new GameChangeTurnTimerCommand(gameId, timerExpired: false));

        Timer timerPerTurn = await dispatcher.Dispatch(new GetPlayerTurnTimerQuery(gameId));

        if (gameAction.DrawDomino is not null)
        {
            dtoPlayerPlaying.Moves = new MoveDto
            {
                Domino = new DominoDto
                {
                    Side1 = gameAction.DrawDomino!.Side1,
                    Side2 = gameAction.DrawDomino!.Side2
                }
            };
            Dictionary<long, int> numberOfDomino = await dispatcher.Dispatch(new GameGetNumberOfDominoQuery(game.Id));
            NumberOfDominoPerPlayerDto dtoNumberDomino = DtoBuilder.GetNumberOfDominoPerPlayerDto(numberOfDomino);

            foreach (IClient clientInGame in clientsInGame)
            {
                if (clientInGame.User!.Id == dto.IdUserPlayed)
                {
                    await clientInGame.SendAsync(new NetworkFrame([
                        MessageFrameBuilder.PlayerPlaysFrame(dtoPlayerPlaying),
                            MessageFrameBuilder.ChangePlayerTurnFrame(DtoBuilder.GetPlayerTurnDto(game.PlayerPlaying.Id, DtoBuilder.GetTimerDto(timerPerTurn))),
                            MessageFrameBuilder.NumberOfDominoPerPlayerFrame(dtoNumberDomino)
                    ]));
                }
                else
                {
                    await clientInGame.SendAsync(new NetworkFrame([
                        MessageFrameBuilder.PlayerPlaysFrame(dto),
                            MessageFrameBuilder.ChangePlayerTurnFrame(DtoBuilder.GetPlayerTurnDto(game.PlayerPlaying.Id, DtoBuilder.GetTimerDto(timerPerTurn))),
                            MessageFrameBuilder.NumberOfDominoPerPlayerFrame(dtoNumberDomino)
                    ]));
                }
            }
        }
        else
        {
            Dictionary<long, int> numberOfDomino = await dispatcher.Dispatch(new GameGetNumberOfDominoQuery(game.Id));
            NumberOfDominoPerPlayerDto dtoNumberDomino = DtoBuilder.GetNumberOfDominoPerPlayerDto(numberOfDomino);

            foreach (IClient clientInGame in clientsInGame)
            {
                await clientInGame.SendAsync(new NetworkFrame([
                    MessageFrameBuilder.ChangePlayerTurnFrame(DtoBuilder.GetPlayerTurnDto(game.PlayerPlaying.Id, DtoBuilder.GetTimerDto(timerPerTurn))),
                        MessageFrameBuilder.NumberOfDominoPerPlayerFrame(dtoNumberDomino)
                ]));
            }
        }
    }

    private async Task SendPlayerPossibleMoves(List<IClient> clientsInGame)
    {
        Game game = await dispatcher.Dispatch(new GetGameForPlayerQuery(clientsInGame[0]));
        PossibleMovesDto possibleMovesdto = DtoBuilder.GetPlayerPossibleMovesDto(game);
        await clientsInGame.First(c => c.User!.Id == game.PlayerPlaying.Id).SendAsync(new NetworkFrame(MessageFrameBuilder.PossibleMovesFrame(possibleMovesdto)));
    }

    private async Task SendEndGame(int gameId, List<IClient> clientsInGame)
    {
        Game game = await dispatcher.Dispatch(new GameEndingCommand(gameId));
        EndGameDto endGameDto = DtoBuilder.GetEndGameDto(true, game);
        foreach (IClient clientInGame in clientsInGame)
            await clientInGame.SendAsync(new NetworkFrame(MessageFrameBuilder.CheckEndGameFrame(endGameDto)));
    }

    private async Task SendFriendRequestCallback(MessageFrame frame, IClient client)
    {
        FriendDto dto = frame.GetObjectFromMessage<FriendDto>();
        await dispatcher.Dispatch(new SendFriendRequestCommand(dto.Login, client));
        await SendOkToClient(client, frame.CommandType);
    }

    private async Task DeclineFriendRequestCallback(MessageFrame frame, IClient client)
    {
        FriendDto dto = frame.GetObjectFromMessage<FriendDto>();
        await dispatcher.Dispatch(new DeclineFriendRequestCommand(dto.Login, client));
        await SendOkToClient(client, frame.CommandType);
    }

    private async Task AcceptFriendRequestCallback(MessageFrame frame, IClient client)
    {
        FriendDto dto = frame.GetObjectFromMessage<FriendDto>();
        await dispatcher.Dispatch(new AcceptFriendRequestCommand(dto.Login, client));
        await SendOkToClient(client, frame.CommandType);
    }

    private async Task GetAllFriendRequestsCallback(MessageFrame _, IClient client)
    {
        List<FriendRequest> friendRequests = await dispatcher.Dispatch(new GetAllFriendRequestsQuery(client));
        ResponseObjectDto<FriendRequestsDto> response = DtoBuilder.GetFriendRequestsDto(friendRequests);
        await client.SendAsync(new NetworkFrame(MessageFrameBuilder.ResponseFrame(response, FrameCommandType.GetAllFriendRequests)));
    }

    private async Task RemoveFriendCallback(MessageFrame frame, IClient client)
    {
        FriendDto friendDto = frame.GetObjectFromMessage<FriendDto>();
        await dispatcher.Dispatch(new RemoveFriendCommand(friendDto.Login, client));
        await SendOkToClient(client, frame.CommandType);
    }

    private async Task GetAllFriendsCallback(MessageFrame _, IClient client)
    {
        List<Friend> friends = await dispatcher.Dispatch(new GetAllFriendsQuery(client));
        ResponseObjectDto<FriendsDto> response = DtoBuilder.GetFriendsDto(friends);
        await client.SendAsync(new NetworkFrame(MessageFrameBuilder.ResponseFrame(response, FrameCommandType.GetAllFriends)));
    }

    private static async Task SendOkToClient(IClient client, FrameCommandType subCommandType)
    {
        await client.SendAsync(new NetworkFrame(MessageFrameBuilder.ResponseFrame(ResponseDto.Ok(), subCommandType)));
    }
}