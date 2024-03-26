using System.Collections.Generic;

namespace DominoCommon.com.domino.common.Scripts
{
    public class Lobby
    {
        public LobbyPlayer Creator { get; set; }
        public int MaxNumberOfPlayer { get; set; }
        public List<LobbyPlayer> PlayersInLobby { get; set; }
    }
}
