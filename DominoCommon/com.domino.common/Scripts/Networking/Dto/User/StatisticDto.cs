using Newtonsoft.Json;

namespace DominoCommon.com.domino.common.Scripts.Networking.Dto.User
{
    public class StatisticDto
    {
        [JsonProperty(PropertyName = "gp")]
        public int NumberOfGamePlayed { get; set; }

        [JsonProperty(PropertyName = "gw")]
        public int NumberOfGameWon { get; set; }

        [JsonProperty(PropertyName = "gl")]
        public int NumberOfGameLost { get; set; }
    }
}
