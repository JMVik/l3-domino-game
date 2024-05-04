using System.Collections.Generic;
using System.Linq;

using DominoCommon.com.domino.common.Scripts.Networking;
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
    private readonly List<LobbyPlayerListItem> playersListItem = new();

    private void Start()
    {
        client ??= Networking.Instance.GetClient();
        client.EventHandlers.PlayerJoinedLobbyEvent += PlayerJoinedLobbyCallback;
        client.EventHandlers.PlayerLeftLobbyEvent += PlayerLeftLobbyCallback;
        client.EventHandlers.LobbyCreatorChangedEvent += LobbyCreatorChangedCallback;
    }

    private void OnDestroy()
    {
        client.EventHandlers.PlayerJoinedLobbyEvent -= PlayerJoinedLobbyCallback;
        client.EventHandlers.PlayerLeftLobbyEvent -= PlayerLeftLobbyCallback;
        client.EventHandlers.LobbyCreatorChangedEvent -= LobbyCreatorChangedCallback;
    }

    private void PlayerJoinedLobbyCallback(PlayerDto dto)
    {
        playersListItem.Add(CreateLobbyPlayerListItem(dto));
    }

    private void PlayerLeftLobbyCallback(PlayerDto dto)
    {
        foreach (LobbyPlayerListItem lpli in playersListItem.ToList())
        {
            if (lpli.PlayerId != dto.Id) continue;
            playersListItem.Remove(lobbyPlayer);
            Destroy(lpli.gameObject);
        }
    }

    private void LobbyCreatorChangedCallback(PlayerDto dto)
    {
        lobbyCreatorText.text = $"Créateur du salon : {dto.Name}";
    }

    private void SetTextInfo(LobbyDto lobby)
    {
        lobbyNameText.text = lobby.Name;
        lobbyVisibilityText.text = lobby.IsPublic ? "Salon public" : "Salon privé";
        lobbyMaxNumberOfPlayerText.text = $"Maximum de joueur : {lobby.MaxNumberOfPlayer}";
        lobbyCreatorText.text = $"Créateur du salon : {lobby.Creator.Name}";
    }

    private void SetPlayerList(LobbyDto lobby)
    {
        foreach (PlayerDto player in lobby.Players)
        {
            if (player.Id == client.User.Id) continue;
            playersListItem.Add(CreateLobbyPlayerListItem(player));
        }
    }

    private void SetCurrentPlayer()
    {
        lobbyPlayer.SetUpPlayer(new PlayerDto
        {
            Id = client.User.Id,
            Name = client.User.Login
        });
    }

    private LobbyPlayerListItem CreateLobbyPlayerListItem(PlayerDto player)
    {
        GameObject lobbyPlayerPanel = Instantiate(lobbyPlayerPrefab, lobbyPlayersContainer.transform);
        LobbyPlayerListItem lpli = lobbyPlayerPanel.GetComponent<LobbyPlayerListItem>();
        lpli.SetUpPlayer(player);
        return lpli;
    }

    public void SetUp(LobbyDto lobby)
    {
        // We have to do this here and not in Start because it happens that the Start fonction is called after the setup in our logic
        client ??= Networking.Instance.GetClient();

        SetTextInfo(lobby);
        SetCurrentPlayer();
        SetPlayerList(lobby);
    }

    public void LeaveLobby()
    {
        client.AddToSendQueue(MessageFrameHelper.LeaveLobbyFrame());
    }
}
