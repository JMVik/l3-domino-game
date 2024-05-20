using System;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.MessageFrame;

using UnityEngine;
using UnityEngine.SceneManagement;

using Color = UnityEngine.Color;

public class MenuPrincipal : MonoBehaviour
{
    [SerializeField] private RegistrationForm registrationForm;
    [SerializeField] private ConnectionForm connectionForm;
    [SerializeField] private GameObject connectionGameObject;
    [SerializeField] private GameObject registrationGameObject;
    [SerializeField] private PopupManager popupManager;

    private IClient client;

    private void Start()
    {
        client = Networking.Instance.GetClient();
        
        registrationForm.RegisterButtonClicked += RegisterButtonCallback;
        connectionForm.ConnectionButtonClicked += ConnectionButtonCallback;
        
        client.EventHandlers.RegistrationResponseEvent += RegistrationResponseCallback;
        client.EventHandlers.ConnectionResponseEvent += ConnectionResponseCallback;
        client.EventHandlers.DisconnectionResponseEvent += DisconnectionResponseCallback;
    }

    private void OnDestroy()
    {
        registrationForm.RegisterButtonClicked -= RegisterButtonCallback;
        connectionForm.ConnectionButtonClicked -= ConnectionButtonCallback;

        client.EventHandlers.RegistrationResponseEvent -= RegistrationResponseCallback;
        client.EventHandlers.ConnectionResponseEvent -= ConnectionResponseCallback;
        client.EventHandlers.DisconnectionResponseEvent -= DisconnectionResponseCallback;
    }

    private void RegisterButtonCallback()
    {
        client.AddToSendQueue(MessageFrameBuilder.RegistrationFrame(
            new RegistrationDto
            {
                Email = registrationForm.EmailInput.text,
                Login = registrationForm.LoginInput.text,
                Password = registrationForm.PasswordInput.InputPassword.text,
                Birthdate = DateTime.ParseExact(registrationForm.BirthdayInput.text, "dd/MM/yyyy", null)
            }
        ));
    }

    private void RegistrationResponseCallback(ResponseDto dto)
    {
        if (dto.OkResult)
        {
            popupManager.ShowMessage("inscription réussie", Color.green);
            registrationGameObject.SetActive(false);
            connectionGameObject.SetActive(true);
        }
        else
        {
            popupManager.ShowMessage($"erreur d'inscription {dto.ErrorType}", Color.red);
        }
    }

    private void ConnectionButtonCallback()
    {
        client.AddToSendQueue(MessageFrameBuilder.ConnectionFrame(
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
            SceneManager.LoadScene(1);
        }
        else
        {
            popupManager.ShowMessage($"erreur de connexion {dto.ErrorType}", Color.red);
        }
    }

    private void DisconnectionResponseCallback(ResponseDto dto)
    {
        if (dto.OkResult)
        {
            popupManager.ShowMessage("déconnexion réussie", Color.green);
        }
        else
        {
            popupManager.ShowMessage($"erreur de déconnexion {dto.ErrorType}", Color.red);
        }
    }

    public void Quit()
    {
        Application.Quit();
    }
}
