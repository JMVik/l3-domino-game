using DominoCommon.com.domino.common.Scripts;
using DominoCommon.com.domino.common.Scripts.Networking;

namespace Application.Interfaces;

public interface IClient
{
    int Id { get; }
    bool IsLoggedIn { get; set; }
    User? User { get; set; } // Updated when logged in

    bool IsConnected(); // In terms of network connection
    Task<MessageFrame> ReceiveAsync();
    Task SendAsync(MessageFrame frame);
}
