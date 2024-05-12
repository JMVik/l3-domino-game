using Newtonsoft.Json;

namespace DominoCommon.com.domino.common.Scripts.Networking.Dto.User
{
    public class UpdateProfileDto
    {
        [JsonProperty(PropertyName = "p")]
        public string Pseudo { get; set; }

        [JsonProperty(PropertyName = "e")]
        public string Email { get; set; }
    }
}
