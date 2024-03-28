using System.Collections.Generic;

namespace DominoCommon.com.domino.common.Scripts.Networking.Dto.Lobby
{
    public class LobbiesDto
    {
        public List<LobbyDto> Lobbies { get; } = new List<LobbyDto>();
        
        public LobbiesDto(List<Scripts.Lobby> lobbies)
        {
            foreach (Scripts.Lobby lobby in lobbies)
            {
                Lobbies.Add(new LobbyDto
                {
                    Id = lobby.Id,
                    MaxNumberOfPlayer = lobby.MaxNumberOfPlayer
                });
            }
        }
    }
}
