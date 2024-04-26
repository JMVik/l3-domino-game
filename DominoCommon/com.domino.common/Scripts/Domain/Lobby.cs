using System.Collections.Generic;

namespace DominoCommon.com.domino.common.Scripts.Domain
{
    public class Lobby
    {
        public int Id { get; set; }
        public LobbyPlayer Creator { get; set; }
        public int MaxNumberOfPlayer { get; set; }
        public List<LobbyPlayer> PlayersInLobby { get; set; }
        public Timer Timer { get; set; } = new Timer();

        public bool IsEmpty()
        {
            return PlayersInLobby.Count == 0;
        }
    }
}
