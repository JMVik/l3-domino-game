using System.Collections.Generic;

using Newtonsoft.Json;

namespace DominoCommon.com.domino.common.Scripts.Networking.Dto.Game
{
    public class EndGameDto
    {
        [JsonProperty(PropertyName = "g")]
        public bool GameFinished { get; set; }

        [JsonProperty(PropertyName = "c")]
        public List<long> Classement { get; set; }
    }
}
