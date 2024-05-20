using Newtonsoft.Json;
using System;

namespace DominoCommon.com.domino.common.Scripts.Networking.Dto.User
{
    public class InfoProfileDto
    {
        [JsonProperty(PropertyName = "l")]
        public string Login { get; set; }

        [JsonProperty(PropertyName = "e")]
        public string Email { get; set; }

        [JsonProperty(PropertyName = "s")]
        public int Score { get; set; }

        [JsonProperty(PropertyName = "d")]
        public DateTime DateSignup { get; set; }

        [JsonProperty(PropertyName = "b")]
        public DateTime Birthdate { get; set; }

        [JsonProperty(PropertyName = "n")]
        public string Nationality { get; set; }

        [JsonProperty(PropertyName = "st")]
        public StatisticDto Statistic { get; set; }
    }
}
