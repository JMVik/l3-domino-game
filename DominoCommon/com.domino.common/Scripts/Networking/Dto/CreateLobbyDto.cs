using System;
using System.Collections.Generic;

namespace DominoCommon.com.domino.common.Scripts.Networking.Dto
{
    [Serializable]
    public class CreateLobbyDto
    {
        public long CreatorId { get; set; }
        public int NumberOfPlayer { get; set; }
        public List<User> PlayersInLobby { get; set; }
    }
}
