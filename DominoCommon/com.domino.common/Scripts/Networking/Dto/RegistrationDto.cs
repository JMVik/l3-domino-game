using System;

namespace DominoCommon.com.domino.common.Scripts.Networking.Dto
{
    [Serializable]
    public class RegistrationDto
    {
        public string Login { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
    }
}
