using System.Collections.Generic;

namespace DominoCommon.com.domino.common.Scripts
{
    public class Lobby
    {
        public int Id { get; set; }
        public LobbyPlayer Creator { get; set; }
        public int MaxNumberOfPlayer { get; set; }
        public List<LobbyPlayer> PlayersInLobby { get; set; }
        public int Timer { get; set; } = -1;

        public bool IsEmpty()
        {
            return PlayersInLobby.Count == 0;
        }
    }
}
