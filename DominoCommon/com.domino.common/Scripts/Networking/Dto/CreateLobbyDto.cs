using System;

namespace DominoCommon.com.domino.common.Scripts.Networking.Dto
{
    [Serializable]
    public class CreateLobbyDto
    {
        public LobbyPlayer Creator { get; set; }
        public int MaxNumberOfPlayer { get; set; }
    }
}
