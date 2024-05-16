using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Lobby;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.MessageFrame;

using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPlayPrincipal : MonoBehaviour
{
    [SerializeField] private PopupManager popupMainPanel;
    [SerializeField] private GameObject loadingScreenGameObject;
    [SerializeField] private InLobby inLobby;

    public static bool ShowSucessfulConnection = true;

    private IClient client;

    private void Start()
    {
        if (ShowSucessfulConnection)
        {
            ShowSucessfulConnection = false;
            popupMainPanel.ShowMessage("Connexion réussie", Color.green);
        }
        client = Networking.Instance.GetClient();
        //client.AddToSendQueue(MessageFrameBuilder.JoinGlobalChatFrame());

        // Temp
        client.AddToSendQueue(MessageFrameBuilder.ConnectionFrame(new LoggingDto
        {
            Login = "test",
            Password = "test"
        }));


        client.EventHandlers.CreateLobbyResponseEvent += JoinLobbyCallback;
        client.EventHandlers.JoinLobbyResponseEvent += JoinLobbyCallback;
    }

    private void OnDestroy()
    {
        client.EventHandlers.CreateLobbyResponseEvent -= JoinLobbyCallback;
        client.EventHandlers.JoinLobbyResponseEvent -= JoinLobbyCallback;
    }

    public void Disconnect()
    {
        client.AddToSendQueue(MessageFrameBuilder.DisconnectionFrame());
        SceneManager.LoadScene(0);
    }

    public void Quit()
    {
        Application.Quit();
    }

    private void JoinLobbyCallback(ResponseObjectDto<LobbyDto> dto)
    {
        if (dto.OkResult)
        {
            gameObject.SetActive(false);
            inLobby.gameObject.SetActive(true);
            inLobby.SetUp(dto.Object);
        }
    }

    public void GoToRankedGame()
    {
        //loadingScreenGameObject.SetActive(true);
        //loadingScreenGameObject.GetComponent<LoadingScreen>().LoadingScreenFunction();
        client.AddToSendQueue(MessageFrameBuilder.JoinRankedFrame());
    }
}
