using DominoCommon.com.domino.common.Scripts.Networking;

using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPlayPrincipal : MonoBehaviour
{
    [SerializeField] private PopupManager popupMainPanel;

    private IClient client;

    private void Start()
    {
        client = Networking.Instance.GetClient();
        if (popupMainPanel.isActiveAndEnabled)
        {
            popupMainPanel.ShowMessage("Connexion réussie", Color.green);
        }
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
}
