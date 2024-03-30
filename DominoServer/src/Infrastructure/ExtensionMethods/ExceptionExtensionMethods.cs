using Application.Exceptions;

using DominoCommon.com.domino.common.Scripts.Networking;

namespace Infrastructure.ExtensionMethods;

public static class ExceptionExtensionMethods
{
    private static readonly Dictionary<Type, ErrorTypes> TypesDict = new()
    {
        { typeof(UserAlreadyExistException), ErrorTypes.UserAlreadyExist },
        { typeof(UserNotExistingException), ErrorTypes.WrongLoggingOrPassword },
        { typeof(PlayerAlreadyCreatedALobbyException), ErrorTypes.CreationLobbyFailed },
        { typeof(MaxNumberOfPlayerReachedException), ErrorTypes.LobbyFull },
        { typeof(PlayerAlreadyInALobbyException), ErrorTypes.AlreadyInALobby },
        { typeof(PlayerNotInALobbyException), ErrorTypes.PlayerNotInALobby },
        { typeof(LobbyNotExistingException), ErrorTypes.LobbyNotFound },
        { typeof(WrongPasswordException), ErrorTypes.WrongLoggingOrPassword },
        { typeof(ClientAlreadyLoggedInException), ErrorTypes.UserAlreadyLoggedIn },
        { typeof(ClientAlreadyLogoutException), ErrorTypes.UserAlreadyLoggedOut },
    };

    public static ErrorTypes ToErrorType(this Exception exception)
    {
        return TypesDict.ContainsKey(exception.GetType()) ? TypesDict[exception.GetType()] : ErrorTypes.Unknown;
    }
}
