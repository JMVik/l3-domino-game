using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;

public interface IClient
{
    MessageFrameEventHandler EventHandlers { get; }
    UserDto User { get; } // Can be null if not connected

    void Start();
    void Stop();
    void AddToSendQueue(MessageFrame frame);
}
