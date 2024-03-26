using DominoCommon.com.domino.common.Scripts.Exceptions;
using System.Collections.Generic;

namespace DominoCommon.com.domino.common.Scripts
{
    public class Lobby
    {
        public long CreatorId { get; set; }
        public int NumberOfPlayer { get; set; }
        public List<User> PlayersInLobby { get; set; }
    }
}
