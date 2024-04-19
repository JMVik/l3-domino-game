using Assets.Scripts.src;

using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;

using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    [SerializeField] private RegistrationForm registrationForm;
    [SerializeField] private ConnectionForm connectionForm;
    [SerializeField] private GameObject connectionGameObject;
    [SerializeField] private GameObject registrationGameObject;
    [SerializeField] private PopupManager popupManager;

    public static bool ConnectionSucess;

    private IClient client;

    private void Start()
    {
        ConnectionSucess = false;
        client = Networking.Instance.GetClient();
        registrationForm.RegisterButtonClicked += RegisterButtonCallback;
        client.EventHandlers.RegistrationResponseEvent += RegistrationResponseCallback;
        connectionForm.ConnectionButtonClicked += ConnectionButtonCallback;
        client.EventHandlers.ConnectionResponseEvent += ConnectionResponseCallback;
    }

    private void OnDestroy()
    {
        registrationForm.RegisterButtonClicked -= RegisterButtonCallback;
        client.EventHandlers.RegistrationResponseEvent -= RegistrationResponseCallback;
        connectionForm.ConnectionButtonClicked -= ConnectionButtonCallback;
        client.EventHandlers.ConnectionResponseEvent -= ConnectionResponseCallback;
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

    private void ConnectionButtonCallback()
    {
        client.AddToSendQueue(MessageFrameHelper.ConnectionFrame(
            new LoggingDto
            {
                Login = connectionForm.LoginInput.text,
                Password = connectionForm.PasswordInput.InputPassword.text
            }
        ));
    }

    private void ConnectionResponseCallback(ResponseDto dto)
    {
        if (dto.OkResult)
        {
            ConnectionSucess = true;
            SceneManager.LoadScene(1);
        }
        else
        {
            ConnectionSucess = false;
        }
    }

    public void Quit()
    {
        Application.Quit();
    }
}
