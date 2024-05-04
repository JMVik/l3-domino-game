using System.Collections.Generic;

namespace DominoCommon.com.domino.common.Scripts.Networking.Dto.Lobby
{
    public class LobbyDto
    {
        public int Id { get; set; }
        public PlayerDto Creator { get; set; }
        public List<PlayerDto> Players { get; set; } = new List<PlayerDto>();
        public string Name { get; set; }
        public int MaxNumberOfPlayer { get; set; }
        public bool IsPublic { get; set; }
    }
}
