using DominoCommon.com.domino.common.Scripts.Networking.Dto;

using TMPro;

using UnityEngine;

public class LobbyPlayerListItem : MonoBehaviour
{
    [SerializeField] private TMP_Text playerNameText;
    [SerializeField] private TMP_Text playerEloText;
    [SerializeField] private GameObject playerReadyGameObject;

    public long PlayerId { get; private set; }
    public bool IsReady { get; private set; }

    public void SetUpPlayer(PlayerDto playerDto)
    {
        PlayerId = playerDto.Id;
        playerNameText.text = playerDto.Name;
        playerEloText.text = string.Empty;
    }

    public void PlayerReadyChanged(bool isReady)
    {
        playerReadyGameObject.SetActive(isReady);
        IsReady = isReady;
    }
}
