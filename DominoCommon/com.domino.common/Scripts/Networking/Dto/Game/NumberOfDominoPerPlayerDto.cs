using System.Collections.Generic;

namespace DominoCommon.com.domino.common.Scripts.Networking.Dto.Game
{
    public class NumberOfDominoPerPlayerDto
    {
        public Dictionary<long, int> NumberOfDomino { get; set; } = new Dictionary<long, int>();
    }
}
