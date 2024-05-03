using DominoCommon.com.domino.common.Scripts.Networking.Dto;

using TMPro;

using UnityEngine;

public class LobbyPlayerListItem : MonoBehaviour
{
    [SerializeField] private TMP_Text playerNameText;
    [SerializeField] private TMP_Text playerEloText;

    public void SetUpPlayer(PlayerDto playerDto)
    {
        playerNameText.text = playerDto.Name;
        playerEloText.text = string.Empty;
    }
}
