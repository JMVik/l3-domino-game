using System.Collections.Generic;
using System.Linq;

using DominoCommon.com.domino.common.Scripts.Networking.Dto.Game;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Lobby;

using UnityEngine;

public class PlayerRankings : MonoBehaviour
{
    [SerializeField] private List<PlayerRank> playerRanks = new();

    public void ShowRankings(LobbyDto lobby, EndGameDto dto)
    {
        if (!dto.NormalFinish)
        {
            //TODO:
            return;
        }

        foreach (PlayerRank rank in playerRanks)
        {
            rank.gameObject.SetActive(false);
        }

        for (int i = 0; i < dto.Classement.Count && i < 3; i++)
        {
            playerRanks[i].gameObject.SetActive(true);
            playerRanks[i].SetPlayer(lobby.Players.First(p => p.Id == dto.Classement[i]));
        }
    }
}
