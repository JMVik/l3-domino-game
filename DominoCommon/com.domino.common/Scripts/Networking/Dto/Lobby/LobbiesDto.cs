using System.Collections.Generic;

namespace DominoCommon.com.domino.common.Scripts.Networking.Dto.Lobby
{
    using DominoCommon.com.domino.common.Scripts.Domain;

    public class LobbiesDto
    {
        public List<LobbyDto> Lobbies { get; } = new List<LobbyDto>();

        // None constructor because of deserializer
        public LobbiesDto()
        {
            
        }

        public LobbiesDto(List<Lobby> lobbies)
        {
            foreach (Lobby lobby in lobbies)
            {
                Lobbies.Add(new LobbyDto
                {
                    Id = lobby.Id,
                    MaxNumberOfPlayer = lobby.MaxNumberOfPlayer,
                    NumberOfPlayer = lobby.PlayersInLobby.Count
                });
            }
        }
    }
}
