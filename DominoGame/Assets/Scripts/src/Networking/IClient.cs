using DominoCommon.com.domino.common.Scripts.Networking;

public interface IClient
{
    MessageFrameEventHandler EventHandlers { get; }

    void Start();
    void Stop();
    void AddToSendQueue(MessageFrame frame);
}
