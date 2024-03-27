using Application.Exceptions;

using DominoCommon.com.domino.common.Scripts.Networking;

namespace Infrastructure.ExtensionMethods;

public static class ExceptionExtensionMethods
{
    private static readonly Dictionary<Type, ErrorTypes> TypesDict = new()
    {
        { typeof(UserAlreadyExistException), ErrorTypes.UserAlreadyExist },
        { typeof(UserNotExistingException), ErrorTypes.WrongLoggingOrPassword }
    };

    public static ErrorTypes ToErrorType(this Exception exception)
    {
        return TypesDict.ContainsKey(exception.GetType()) ? TypesDict[exception.GetType()] : ErrorTypes.Unknown;
    }
}
