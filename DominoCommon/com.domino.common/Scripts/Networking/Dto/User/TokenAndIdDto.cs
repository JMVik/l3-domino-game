using System;

namespace DominoCommon.com.domino.common.Scripts.Networking.Dto.User
{
    public class TokenAndIdDto
    {
        public long UserId { get; set; }
        public string Token { get; set; }

        // Default constructor because of deserializer
        public TokenAndIdDto()
        {
            
        }

        public TokenAndIdDto(Guid token, long id)
        {
            UserId = id;
            Token = token.ToString();
        }
    }
}
