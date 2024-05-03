using System;

using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Lobby;

/// <summary>
/// Cette classe est utilisée par Client.cs
/// On peut se subscribe à un event en passant par Client.EventHandler.NomDeLEvent += NomDeLaMethode
/// ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠
/// Il ne faut pas oublier de s'unsubscribe en faisant Client.EventHandler.NomDeLEvent -= NomDeLaMethode
/// dans l'event OnDisable ou OnDestroy du GameObject.
/// ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠ ⚠
/// </summary>
public class MessageFrameEventHandler
{
    public event Action<ResponseDto> RegistrationResponseEvent;
    public event Action<ResponseDto> ConnectionResponseEvent;
    public event Action<ResponseDto> DisconnectionResponseEvent;
    public event Action<ResponseObjectDto<LobbiesDto>> GetAllLobbiesResponseEvent;
    public event Action<ResponseObjectDto<LobbyDto>> CreateLobbyResponseEvent;

    public void MessageFrameReceive(MessageFrame frame)
    {
        switch (frame.SubCommandType)
        {
            case FrameCommandType.Registration:
                RegistrationResponseEvent?.Invoke(frame.GetObjectFromMessage<ResponseDto>());
                break;
            case FrameCommandType.Connection:
                // Even if the server gives us more than a simple ResponseDto, we don't need to pass this information to the event
                ConnectionResponseEvent?.Invoke(frame.GetObjectFromMessage<ResponseDto>());
                break;
            case FrameCommandType.Disconnection:
                DisconnectionResponseEvent?.Invoke(frame.GetObjectFromMessage<ResponseDto>());
                break;
            case FrameCommandType.GetAllLobbies:
                GetAllLobbiesResponseEvent?.Invoke(frame.GetObjectFromMessage<ResponseObjectDto<LobbiesDto>>());
                break;
            case FrameCommandType.CreationLobby:
                CreateLobbyResponseEvent?.Invoke(frame.GetObjectFromMessage<ResponseObjectDto<LobbyDto>>());
                break;
        }
    }
}
