using DominoCommon.com.domino.common.Scripts;
using DominoCommon.com.domino.common.Scripts.Networking;

namespace Application.Interfaces;

public interface IClient
{
    int Id { get; } // Client id
    bool IsLoggedIn { get; set; }
    User? User { get; set; } // Updated when logged in

    bool IsConnected(); // In terms of network connection
    void CloseConnection();
    Task<MessageFrame> ReceiveAsync();
    Task SendAsync(MessageFrame frame);
}
