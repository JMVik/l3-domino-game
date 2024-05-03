using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Lobby;

using TMPro;

using UnityEngine;

public class InLobby : MonoBehaviour
{
    [SerializeField] private TMP_Text lobbyNameText;
    [SerializeField] private TMP_Text lobbyVisibilityText;
    [SerializeField] private TMP_Text lobbyMaxNumberOfPlayerText;
    [SerializeField] private TMP_Text lobbyCreatorText;

    [SerializeField] private GameObject lobbyPlayersContainer;
    [SerializeField] private LobbyPlayerListItem lobbyPlayer;
    [SerializeField] private GameObject lobbyPlayerPrefab;

    private IClient client;
    
    public void SetUp(LobbyDto lobby)
    {
        // We have to do this here and not in Start because it happens that the Start fonction is called
        // after the setup in our logic
        client = Networking.Instance.GetClient();

        lobbyNameText.text = lobby.Name;
        lobbyVisibilityText.text = lobby.IsPublic ? "Salon public" : "Salon privé";
        lobbyMaxNumberOfPlayerText.text = $"Maximum de joueur : {lobby.MaxNumberOfPlayer}";
        lobbyCreatorText.text = $"Créateur du salon : {lobby.Creator}";

        lobbyPlayer.SetUpPlayer(new PlayerDto
        {
            Id = client.User.Id,
            Name = client.User.Login
        });
    }
}
