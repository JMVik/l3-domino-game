using System.Collections.Generic;

namespace DominoCommon.com.domino.common.Scripts.Domain
{
    public class Game
    {
        public List<LobbyPlayer> Players { get; set; } = new List<LobbyPlayer>();
        public int Id { get; set; }
    }
}