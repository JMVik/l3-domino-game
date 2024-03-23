using Application.Exceptions;

using DominoCommon.com.domino.common.Scripts.Networking;

namespace Infrastructure.Services;

public class ServerCommandHandler
{
    private static readonly Dictionary<FrameCommandType, Func<MessageFrame, bool>> commandHandlers = new()
    {
        { FrameCommandType.Default, DefaultAction },
        { FrameCommandType.Connexion, ConnexionAction }
    };

    public static bool ConnexionAction(MessageFrame frame)
    {
        if (frame.CommandType == FrameCommandType.Connexion)
        {
            return true;
        }
        return false;
    }

    public static bool DefaultAction(MessageFrame frame)
    {
        if (frame.CommandType == FrameCommandType.Default)
        {
            return true;
        }
        return false;
    }

    public static Func<MessageFrame, bool> GetAction(MessageFrame frame)
    {
        if (commandHandlers.TryGetValue(frame.CommandType, out Func<MessageFrame, bool>? action))
        {
            return action;
        }
        throw new CmdIdNotExistingException($"No handler for FrameCommandType : {frame.CommandType}");
    }
}
