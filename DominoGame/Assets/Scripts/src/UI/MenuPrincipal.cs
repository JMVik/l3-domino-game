using Assets.Scripts.src;

using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;

using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    [SerializeField] private RegistrationForm registrationForm;
    [SerializeField] private GameObject connectionGameObject;
    [SerializeField] private GameObject registrationGameObject;
    [SerializeField] private PopupManager popupManager;

    private IClient client;

    private void Start()
    {
        client = Networking.Instance.GetClient();
        registrationForm.RegisterButtonClicked += RegisterButtonCallback;
        client.EventHandlers.RegistrationResponseEvent += RegistrationResponseCallback;
    }

    private void OnDestroy()
    {
        registrationForm.RegisterButtonClicked -= RegisterButtonCallback;
        client.EventHandlers.RegistrationResponseEvent -= RegistrationResponseCallback;
    }

    private void RegisterButtonCallback()
    {
        client.AddToSendQueue(MessageFrameHelper.RegistrationFrame(
            new RegistrationDto
            {
                Email = registrationForm.EmailInput.text,
                Login = registrationForm.LoginInput.text,
                Password = registrationForm.PasswordInput.InputPassword.text
            }
        ));
    }

    private void RegistrationResponseCallback(ResponseDto dto)
    {
        if (dto.OkResult)
        {
            popupManager.ShowMessage("Inscription réussie", Color.green);
            registrationGameObject.SetActive(false);
            connectionGameObject.SetActive(true);
        }
        else
        {
            popupManager.ShowMessage("Erreur d'inscription", Color.red);
        }
    }

    public void ConnectionButtonCallback()
    {
        SceneManager.LoadScene(1);
    }
}
