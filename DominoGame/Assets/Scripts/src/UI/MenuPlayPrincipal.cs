using DominoCommon.com.domino.common.Scripts.Networking;

using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPlayPrincipal : MonoBehaviour
{
    [SerializeField] private PopupManager popupMainPanel;
    [SerializeField] private GameObject loadingScreenGameObject;

    private LoadingScreen loadingScreen;

    private IClient client;

    private void Start()
    {
        client = Networking.Instance.GetClient();
        popupMainPanel.ShowMessage("Connexion réussie", Color.green);
        loadingScreen = loadingScreenGameObject.GetComponent<LoadingScreen>();
    }

    public void Disconnect()
    {
        client.AddToSendQueue(MessageFrameHelper.DisconnectionFrame());
        SceneManager.LoadScene(0);
    }

    public void Quit()
    {
        Application.Quit();
    }

    public void GoToRankedGame()
    {
        loadingScreenGameObject.SetActive(true);
        loadingScreen.LoadingScreenFunction();
    }
}
