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
        handler.RegisterHandler(FrameCommandType.Connexion, ConnexionCallback);
        handler.RegisterHandler(FrameCommandType.Deconnexion, DeconnexionCallback);
        handler.RegisterHandler(FrameCommandType.CreationLobby, CreateLobbyCallback);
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

    private async Task ConnexionCallback(MessageFrame frame, IClient client)
    {
        try
        {
            ConnexionDto dto = frame.Message.FromBase64ToObject<ConnexionDto>();
            await dispatcher.Dispatch(new ConnectUserCommand
            {
                Login = dto.Login,
                Password = dto.Password
            });
        }
        catch (Exception ex)
        {
            logger.LogError("Error with client {id} while connecting : {ex}", client.Id, ex);
        }
    }

    private async Task DeconnexionCallback(MessageFrame frame, IClient client)
    {
        try
        {
            DeconnexionDto dto = frame.Message.FromBase64ToObject<DeconnexionDto>();
            await dispatcher.Dispatch(new DeconnectUserCommand
            {
                Login = dto.Login
            });
        }
        catch (Exception ex)
        {
            logger.LogError("Error with client {id} while connecting : {ex}", client.Id, ex);
        }
    }

    private async Task CreateLobbyCallback(MessageFrame frame, IClient client)
    {
        try
        {
            CreateLobbyDto dto = frame.Message.FromBase64ToObject<CreateLobbyDto>();
            await dispatcher.Dispatch(new CreateLobbyCommand
            {
                Creator = dto.Creator,
                MaxNumberOfPlayer = dto.MaxNumberOfPlayer
            });
        }
        catch (Exception ex)
        {
            logger.LogError("Error with client {id} while creating a lobby : {ex}", client.Id, ex);
        }
    }
}