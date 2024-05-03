using DominoCommon.com.domino.common.Scripts.Networking;

namespace Domain;

public class LobbyPlayer(User user) : User(user)
{
    public bool IsReady { get; set; } = false;
}
