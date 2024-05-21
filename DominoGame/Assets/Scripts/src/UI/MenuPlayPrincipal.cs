using System.Collections.Generic;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Lobby;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.MessageFrame;

using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;

public class MenuPlayPrincipal : MonoBehaviour
{
    [SerializeField] private PopupManager popupMainPanel;
    [SerializeField] private GameObject loadingScreenGameObject;
    [SerializeField] private InLobby inLobby;

    public static bool SucessfulConnection = true;

    private IClient client;


    private readonly Dictionary<string, Dictionary<string, string>> messages =
        new()
        {
            { "en", new Dictionary<string, string>
                {
                    { "SuccessfulConnectionMessage", "Successful Connection" }
                }
            },
            { "es", new Dictionary<string, string>
                {
                    { "SuccessfulConnectionMessage", "Conexion correcta" }
                }
            },
            { "fr-FR", new Dictionary<string, string>
                {
                    { "SuccessfulConnectionMessage", "Connexion réussie" }
                }
            },
            { "de", new Dictionary<string, string>
                {
                    { "SuccessfulConnectionMessage", "erfolgreiche verbindung" }
                }
            }
        };

    private string GetTranslation(string key)
    {
        string currentLanguageCode = LocalizationSettings.SelectedLocale.Identifier.Code;
        if (messages.ContainsKey(currentLanguageCode) && messages[currentLanguageCode].ContainsKey(key))
        {
            return messages[currentLanguageCode][key];
        }

        return key;
    }
    private void Start()
    {
        client = Networking.Instance.GetClient();

        if (SucessfulConnection)
        {
            SucessfulConnection = false;
            string successMessage = GetTranslation("SuccessfulConnectionMessage");
            popupMainPanel.ShowMessage(successMessage, Color.green);

            client.AddToSendQueue(new List<MessageFrame>
            {
                // Temp
                MessageFrameBuilder.ConnectionFrame(new LoggingDto
                {
                    Login = "jm",
                    Password = "jmjmjmjm1"
                }),
                MessageFrameBuilder.ReadyConnectedFrame(),
                MessageFrameBuilder.GetAllFriendsFrame()
            });
        }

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
    
    private void OnEnable()
    {
        LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
    }

    private void OnDisable()
    {
        LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
    }

    private void UpdateErrorMessages()
    {
        string successMessage = GetTranslation("SuccessfulConnectionMessage");
        popupMainPanel.ShowMessage(successMessage, Color.green);
    }
    
    private void OnLocaleChanged(UnityEngine.Localization.Locale locale)
    {
        UpdateErrorMessages();
    }

    public void GoToRankedGame()
    {
        //loadingScreenGameObject.SetActive(true);
        //loadingScreenGameObject.GetComponent<LoadingScreen>().LoadingScreenFunction();
        client.AddToSendQueue(MessageFrameBuilder.JoinRankedFrame());
    }
}
