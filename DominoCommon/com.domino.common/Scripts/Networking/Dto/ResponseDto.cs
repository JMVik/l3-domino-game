using Newtonsoft.Json;

namespace DominoCommon.com.domino.common.Scripts.Networking.Dto
{
    public class ResponseDto
    {
        public bool OkResult { get; set; } = true;

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ErrorTypes? ErrorType { get; set; }

        public static ResponseDto Ok() => new ResponseDto { OkResult = true };
        public static ResponseDto Error(ErrorTypes reason) => new ResponseDto { OkResult = false, ErrorType = reason };
    }
}
