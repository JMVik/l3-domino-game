using DominoCommon.com.domino.common.Scripts.Networking;

namespace Application.Interfaces;

public interface IClient
{
    int Id { get; }

    bool IsConnected();
    Task<MessageFrame> ReceiveAsync();
    Task SendAsync(MessageFrame frame);
}
