using System.Collections.Generic;

namespace DominoCommon.com.domino.common.Scripts.Networking.Dto.Game
{
    public class EndGameDto
    {
        public bool GameFinished { get; set; }
        public List<long> Classement { get; set; }
    }
}
