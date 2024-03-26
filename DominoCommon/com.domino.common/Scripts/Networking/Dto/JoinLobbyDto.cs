using System;

namespace DominoCommon.com.domino.common.Scripts.Networking.Dto
{
    [Serializable]
    public class JoinLobbyDto
    {
        public LobbyPlayer JoiningPlayer { get; set; }
        public Lobby LobbyToJoin { get; set; }
    }
}
