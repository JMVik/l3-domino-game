using Application.Common;
using Application.Interfaces;
using Application.Messages.Commands.Chat;
using Application.Messages.Commands.Game;
using Application.Messages.Commands.Lobby;
using Application.Messages.Commands.User;
using Application.Messages.Queries;
using Domain;
using Domain.Game;
using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Chat;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Game;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Lobby;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;
using DominoCommon.com.domino.common.Scripts.Networking.Frame;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.MessageFrame;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.NetworkFrame;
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
        handler.RegisterHandler(FrameCommandType.ReadyLobbyStateChanged, ReadyLobbyStateChangeCallback);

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
        ResponseObjectDto<ConnectionResponseDto> response = DtoBuilder.GetConnectionResponseDto(userAndGuid);
        await client.SendAsync(new NetworkFrame(MessageFrameBuilder.ResponseFrame(response, FrameCommandType.Connection)));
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
            if (clientToSend.Id == client.Id) continue; // We don't send message to the client who sends it
            await clientToSend.SendAsync(new NetworkFrame(MessageFrameBuilder.ReceiveMessageFrame(dtoToSend)));
        }
    }

    private async Task LeaveGlobalChatCallback(MessageFrame frame, IClient client)
    {
        await dispatcher.Dispatch(new LeaveGlobalChatCommand(client));
        await SendOkToClient(client, FrameCommandType.LeaveGlobalChat);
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
            Dictionary<long, int> numberOfDomino = await dispatcher.Dispatch(new GameGetNumberOfDominoQuery(game.Id));
            NumberOfDominoPerPlayerDto dtoNumberDomino = DtoBuilder.GetNumberOfDominoPerPlayerDto(numberOfDomino);
            foreach (IClient clientInGame in clientsInGame)
            {
                await clientInGame.SendAsync(new NetworkFrame([
                    MessageFrameBuilder.PlayerPlaysFrame(dto),
                    MessageFrameBuilder.ChangePlayerTurnFrame(DtoBuilder.GetPlayerTurnDto(game.PlayerPlaying.Id)),
                    MessageFrameBuilder.NumberOfDominoPerPlayerFrame(dtoNumberDomino)
                ]));
            }
        }
        else if (dto.PlayActionType == PlayActionType.Draw)
        {
            PlayerPlayDto dtoPlayerPlaying = dto;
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
                            MessageFrameBuilder.ChangePlayerTurnFrame(DtoBuilder.GetPlayerTurnDto(game.PlayerPlaying.Id)),
                            MessageFrameBuilder.NumberOfDominoPerPlayerFrame(dtoNumberDomino)
                        ]));
                    }
                    else
                    {
                        await clientInGame.SendAsync(new NetworkFrame([
                            MessageFrameBuilder.PlayerPlaysFrame(dto),
                            MessageFrameBuilder.ChangePlayerTurnFrame(DtoBuilder.GetPlayerTurnDto(game.PlayerPlaying.Id)),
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
                        MessageFrameBuilder.ChangePlayerTurnFrame(DtoBuilder.GetPlayerTurnDto(game.PlayerPlaying.Id)),
                        MessageFrameBuilder.NumberOfDominoPerPlayerFrame(dtoNumberDomino)
                    ]));
                }
            }
        }

        if (gameAction.Type == GameActionType.EndGame)
        {
            EndGameDto endGameDto = DtoBuilder.GetEndGameDto(true, game);
            foreach (IClient clientInGame in clientsInGame)
                await clientInGame.SendAsync(new NetworkFrame(MessageFrameBuilder.CheckEndGameFrame(endGameDto)));
        }
        else if (gameAction.Type == GameActionType.NextPlayerBlocked)
        {
            while (gameAction.Type != GameActionType.EndGame && gameAction.Type != GameActionType.NextPlayerCanPlay)
            {
                await Task.Delay(2000);
                gameAction = await dispatcher.Dispatch(new NextGameActionCommand
                {
                    ActionType = PlayActionType.Draw,
                    GameId = game.Id
                });
                if (gameAction.Type == GameActionType.PlayerCanDraw)
                {
                    PlayerPlayDto dtoPlayerPlaying = dto;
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
                                MessageFrameBuilder.ChangePlayerTurnFrame(DtoBuilder.GetPlayerTurnDto(game.PlayerPlaying.Id)),
                                MessageFrameBuilder.NumberOfDominoPerPlayerFrame(dtoNumberDomino)
                            ]));
                        }
                        else
                        {
                            await clientInGame.SendAsync(new NetworkFrame([
                                MessageFrameBuilder.PlayerPlaysFrame(dto),
                                MessageFrameBuilder.ChangePlayerTurnFrame(DtoBuilder.GetPlayerTurnDto(game.PlayerPlaying.Id)),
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
                            MessageFrameBuilder.PlayerPlaysFrame(dto),
                            MessageFrameBuilder.ChangePlayerTurnFrame(DtoBuilder.GetPlayerTurnDto(game.PlayerPlaying.Id)),
                            MessageFrameBuilder.NumberOfDominoPerPlayerFrame(dtoNumberDomino)
                        ]));
                    }
                }
            }
        }
        else if (gameAction.Type == GameActionType.NextPlayerCanPlay)
        {
            PossibleMovesDto possibleMovesdto = DtoBuilder.GetPlayerPossibleMovesDto(game);
            await clientsInGame.First(c => c.User!.Id == game.PlayerPlaying.Id).SendAsync(new NetworkFrame(MessageFrameBuilder.PossibleMovesFrame(possibleMovesdto)));
        }

        /*
        if (dto.PlayActionType == PlayActionType.PlaceDomino)
        {
            await PlayerPlaceDomino(game.Id, dto, client);
        }
        else if (dto.PlayActionType == PlayActionType.Draw)
        {
            await PlayerDrawDomino(game.Id, dto, client);
        }

        List<IClient> clientsInGame = await dispatcher.Dispatch(new GetAllClientsForGameQuery(game.Id));
        
        bool gameFinished = await dispatcher.Dispatch(new CheckEndGameQuery(game.Id));
        if (gameFinished)
        {
            EndGameDto endGameDto = DtoBuilder.GetEndGameDto(gameFinished, game);
            foreach (IClient clientInGame in clientsInGame)
                await clientInGame.SendAsync(new NetworkFrame(MessageFrameBuilder.CheckEndGameFrame(endGameDto)));
        }

        await SendNextPlayerInfo(game);
        */
    }

    private async Task PlayerPlaceDomino(int gameId, PlayerPlayDto dto, IClient client)
    {
        await dispatcher.Dispatch(new GamePlaceDominoCommand
        {
            GameId = gameId,
            Move = new GameMove(new Domino(dto.Moves.Domino.Side1, dto.Moves.Domino.Side2), dto.Moves.Row, dto.Moves.Col, dto.Moves.Orientation, dto.Moves.PlayerId)
        });

        await SendOkToClient(client, FrameCommandType.PlayerPlays);

        Dictionary<long, int> numberOfDomino = await dispatcher.Dispatch(new GameGetNumberOfDominoQuery(gameId));
        NumberOfDominoPerPlayerDto dtoNumberDomino = DtoBuilder.GetNumberOfDominoPerPlayerDto(numberOfDomino);

        Game game = await dispatcher.Dispatch(new GetGameForPlayerQuery(client));
        List<IClient> clientsInGame = await dispatcher.Dispatch(new GetAllClientsForGameQuery(gameId));
        foreach (IClient clientInGame in clientsInGame)
        {
            await clientInGame.SendAsync(new NetworkFrame([
                MessageFrameBuilder.PlayerPlaysFrame(dto),
                MessageFrameBuilder.ChangePlayerTurnFrame(DtoBuilder.GetPlayerTurnDto(game.PlayerPlaying.Id)),
                MessageFrameBuilder.NumberOfDominoPerPlayerFrame(dtoNumberDomino)
            ]));
        }
    }

    private async Task PlayerDrawDomino(int gameId, PlayerPlayDto dto, IClient client)
    {
        PlayerPlayDto dtoPlayerPlaying = dto;
        Domino domino = await dispatcher.Dispatch(new GameDrawDominoCommand
        {
            GameId = gameId,
            IdUserPlayed = dto.IdUserPlayed
        });
        dtoPlayerPlaying.Moves = new MoveDto
        {
            Domino = new DominoDto
            {
                Side1 = domino.Side1,
                Side2 = domino.Side2
            }
        };

        await SendOkToClient(client, FrameCommandType.PlayerPlays);

        Dictionary<long, int> numberOfDomino = await dispatcher.Dispatch(new GameGetNumberOfDominoQuery(gameId));
        NumberOfDominoPerPlayerDto dtoNumberDomino = DtoBuilder.GetNumberOfDominoPerPlayerDto(numberOfDomino);

        Game game = await dispatcher.Dispatch(new GetGameForPlayerQuery(client));
        List<IClient> clientsInGame = await dispatcher.Dispatch(new GetAllClientsForGameQuery(gameId));
        foreach (IClient clientInGame in clientsInGame)
        {
            if (clientInGame.User!.Id == dto.IdUserPlayed)
            {
                await clientInGame.SendAsync(new NetworkFrame([
                    MessageFrameBuilder.PlayerPlaysFrame(dtoPlayerPlaying),
                    MessageFrameBuilder.ChangePlayerTurnFrame(DtoBuilder.GetPlayerTurnDto(game.PlayerPlaying.Id)),
                    MessageFrameBuilder.NumberOfDominoPerPlayerFrame(dtoNumberDomino)
                ]));
            }
            else
            {
                await clientInGame.SendAsync(new NetworkFrame([
                    MessageFrameBuilder.PlayerPlaysFrame(dto),
                    MessageFrameBuilder.ChangePlayerTurnFrame(DtoBuilder.GetPlayerTurnDto(game.PlayerPlaying.Id)),
                    MessageFrameBuilder.NumberOfDominoPerPlayerFrame(dtoNumberDomino)
                ]));
            }
        }
    }

    private async Task SendNextPlayerInfo(Game game)
    {
        List<IClient> clientsInGame = await dispatcher.Dispatch(new GetAllClientsForGameQuery(game.Id));

        PossibleMovesDto possibleMovesdto = DtoBuilder.GetPlayerPossibleMovesDto(game);
        if (possibleMovesdto.Moves.Count > 0)
        {
            await clientsInGame.First(c => c.User!.Id == game.PlayerPlaying.Id).SendAsync(new NetworkFrame(MessageFrameBuilder.PossibleMovesFrame(possibleMovesdto)));
        }
        else
        {
            bool emptyStack = await dispatcher.Dispatch(new GetDominoStackStateQuery(game.Id));
            if (emptyStack)
            {

            }
            else
            {

            }
        }
    }

    private static async Task SendOkToClient(IClient client, FrameCommandType subCommandType)
    {
        await client.SendAsync(new NetworkFrame(MessageFrameBuilder.ResponseFrame(ResponseDto.Ok(), subCommandType)));
    }
}