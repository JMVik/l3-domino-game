using DominoCommon.com.domino.common.Scripts.Networking;

public interface IClient
{
    MessageFrameEventHandler EventHandlers { get; }
    User User { get; } // Can be null if not connected

    void Start();
    void Stop();
    void AddToSendQueue(MessageFrame frame);
}
