using DominoCommon.com.domino.common.Scripts.Networking;

namespace Application.Interfaces;

public interface IMessageFrameHandler
{
    void RegisterHandler(FrameCommandType commandType, Func<MessageFrame, IClient, Task> handler);
    Task HandleAsync(MessageFrame frame, IClient client);
}
