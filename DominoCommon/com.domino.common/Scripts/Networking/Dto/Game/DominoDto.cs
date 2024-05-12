using Newtonsoft.Json;

namespace DominoCommon.com.domino.common.Scripts.Networking.Dto.Game
{
    public class DominoDto
    {
        [JsonProperty(PropertyName = "s1")]
        public int Side1 { get; set; }

        [JsonProperty(PropertyName = "s2")]
        public int Side2 { get; set; }

        public bool IsDouble()
        {
            return Side1 == Side2;
        }
    }
}
