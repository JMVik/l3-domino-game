using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.MessageFrame;

using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPlayPrincipal : MonoBehaviour
{
    [SerializeField] private PopupManager popupMainPanel;
    [SerializeField] private GameObject loadingScreenGameObject;

    private IClient client;

    private void Start()
    {
        client = Networking.Instance.GetClient();
        popupMainPanel.ShowMessage("Connexion réussie", Color.green);
        // Temp
        //client.AddToSendQueue(MessageFrameBuilder.ConnectionFrame(new LoggingDto()
        //{
        //    Login = "test",
        //    Password = "test"
        //}));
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

    public void GoToRankedGame()
    {
        loadingScreenGameObject.SetActive(true);
        loadingScreenGameObject.GetComponent<LoadingScreen>().LoadingScreenFunction();
    }
}
