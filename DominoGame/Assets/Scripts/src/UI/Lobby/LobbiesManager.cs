using System.Collections.Generic;
using System.Linq;

using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Lobby;

using TMPro;

using UnityEngine;

public class LobbiesManager : MonoBehaviour
{
    [SerializeField] private GameObject lobbyPrefab;
    [SerializeField] private GameObject lobbyContainer;
    [SerializeField] private TMP_Text lobbyCountText;
    [SerializeField] private PopupManager popupLobbyPanel;
    [SerializeField] private CreateLobbyForm createLobbyForm;
    [SerializeField] private InLobby inLobby;

    private IClient client;
    private readonly List<LobbyListItem> lobbyPanels = new();

    private void Start()
    {
        client = Networking.Instance.GetClient();
        client.AddToSendQueue(MessageFrameHelper.GetAllLobbyFrame());

        client.EventHandlers.GetAllLobbiesResponseEvent += GetAllLobbiesCallback;
        client.EventHandlers.CreateLobbyResponseEvent += CreateLobbyCallback;
        createLobbyForm.CreateLobbyButtonClicked += CreateLobbyButtonCallback;
    }

    private void OnDestroy()
    {
        client.EventHandlers.GetAllLobbiesResponseEvent -= GetAllLobbiesCallback;
        client.EventHandlers.CreateLobbyResponseEvent -= CreateLobbyCallback;
        createLobbyForm.CreateLobbyButtonClicked -= CreateLobbyButtonCallback;
    }

    private void GetAllLobbiesCallback(ResponseObjectDto<LobbiesDto> dto)
    {
        if (dto.OkResult)
        {
            lobbyCountText.text = $"{dto.Object.Lobbies.Count} salon(s) actif(s)";
            CreateLobbiesUi(dto);
            DeleteNonExistingLobbies(dto);
        }
        else
        {
            popupLobbyPanel.ShowMessage("error while getting all lobbies", Color.red);
        }
    }

    private void CreateLobbyCallback(ResponseObjectDto<LobbyDto> dto)
    {
        if (dto.OkResult)
        {
            gameObject.SetActive(false);
            inLobby.gameObject.SetActive(true);
            inLobby.SetUp(dto.Object);
        }
        else
        {
            popupLobbyPanel.ShowMessage($"error while creating lobby : {dto.ErrorType}", Color.red);
        }
    }

    private void CreateLobbyButtonCallback()
    {
        client.AddToSendQueue(MessageFrameHelper.CreateLobbyFrame(new CreateLobbyDto
        {
            MaxNumberOfPlayer = 4,
            Name = createLobbyForm.LobbyNameInput.text,
            Public = !createLobbyForm.LobbyPrivate.isOn
        }));
    }

    private void CreateLobbiesUi(ResponseObjectDto<LobbiesDto> dto)
    {
        foreach (LobbyDto lobbyDto in dto.Object.Lobbies)
        {
            LobbyListItem lobbyListItem = lobbyPanels.FirstOrDefault(lp => lp.GetLobbyId() == lobbyDto.Id);
            if (lobbyListItem == null)
            {
                GameObject lobbyUi = Instantiate(lobbyPrefab, lobbyContainer.transform);
                LobbyListItem lli = lobbyUi.GetComponent<LobbyListItem>();
                lli.SetUpLobby(lobbyDto);
                lobbyPanels.Add(lli);
            }
            else
            {
                lobbyListItem.SetUpLobby(lobbyDto);
            }
        }
    }

    private void DeleteNonExistingLobbies(ResponseObjectDto<LobbiesDto> dto)
    {
        foreach (LobbyListItem lobbyPanel in lobbyPanels.ToList()) // Copy of list here
        {
            if (dto.Object.Lobbies.Any(l => l.Id == lobbyPanel.GetLobbyId())) continue;
            lobbyPanels.Remove(lobbyPanel);
            Destroy(lobbyPanel.gameObject);
        }
    }
}
