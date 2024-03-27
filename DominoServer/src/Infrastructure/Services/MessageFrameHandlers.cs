using Application.Commands;
using Application.Commands.Lobby;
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
        handler.RegisterHandler(FrameCommandType.Connexion, ConnexionCallback);
        handler.RegisterHandler(FrameCommandType.Deconnexion, DeconnexionCallback);
        handler.RegisterHandler(FrameCommandType.CreationLobby, CreateLobbyCallback);
        handler.RegisterHandler(FrameCommandType.JoinLobby, JoinLobbyCallback);
    }

    private async Task RegistrationCallback(MessageFrame frame, IClient client)
    {
        RegistrationDto? dto = frame.Message.FromJsonToObject<RegistrationDto>();
        await dispatcher.Dispatch(new CreateUserCommand
        {
            Login = dto.Login,
            Password = dto.Password,
            Email = dto.Email
        });
        logger.LogInformation("New User registrated");
    }

    private async Task ConnexionCallback(MessageFrame frame, IClient client)
    {
        ConnexionDto dto = frame.Message.FromJsonToObject<ConnexionDto>();
        await dispatcher.Dispatch(new ConnectUserCommand
        {
            Login = dto.Login,
            Password = dto.Password
        });
    }

    private async Task DeconnexionCallback(MessageFrame frame, IClient client)
    {
        DeconnexionDto dto = frame.Message.FromJsonToObject<DeconnexionDto>();
        await dispatcher.Dispatch(new DeconnectUserCommand
        {
            Login = dto.Login
        });
    }

    private async Task CreateLobbyCallback(MessageFrame frame, IClient client)
    {
        CreateLobbyDto dto = frame.Message.FromJsonToObject<CreateLobbyDto>();
        await dispatcher.Dispatch(new CreateLobbyCommand
        {
            Creator = dto.Creator,
            MaxNumberOfPlayer = dto.MaxNumberOfPlayer
        });
    }

    private async Task JoinLobbyCallback(MessageFrame frame, IClient client)
    {
        JoinLobbyDto dto = frame.Message.FromJsonToObject<JoinLobbyDto>();
        await dispatcher.Dispatch(new JoinLobbyCommand
        {
            JoiningPlayer = dto.JoiningPlayer,
            LobbyIdToJoin = dto.LobbyIdToJoin
        });
    }
}