using System.Collections.Generic;

using Newtonsoft.Json;

namespace DominoCommon.com.domino.common.Scripts.Networking.Dto.Game
{
    public class PlayerClassementDto
    {
        [JsonProperty(PropertyName = "i")]
        public long Id { get; set; }

        [JsonProperty(PropertyName = "pc")]
        public int Classement { get; set; }

        [JsonProperty(PropertyName = "g")]
        public int Gain { get; set; }
    }
}
