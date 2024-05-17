using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.MessageFrame;

public interface IClient
{
    MessageFrameEventHandler EventHandlers { get; }
    UserDto User { get; } // Can be null if not connected
    bool HasJoinGlobalChat { get; }

    void Start();
    void Stop();
    void AddToSendQueue(MessageFrame frame);
}
