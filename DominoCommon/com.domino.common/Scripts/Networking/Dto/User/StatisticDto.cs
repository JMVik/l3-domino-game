using Newtonsoft.Json;

namespace DominoCommon.com.domino.common.Scripts.Networking.Dto.User
{
    public class StatisticDto
    {
        [JsonProperty(PropertyName = "gp")]
        public int NumberOfGamePlayed { get; set; }

        [JsonProperty(PropertyName = "gw")] // TODO
        public int NumberOfGameWon { get; set; }

        [JsonProperty(PropertyName = "gl")] // TODO
        public int NumberOfGameLost { get; set; }
    }
}
