using System;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.MessageFrame;

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Localization.Settings;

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
            string successMessage = Translation.GetTranslation("SuccessfulInscriptionMessage");
            popupManager.ShowMessage(successMessage, Color.green);
            registrationGameObject.SetActive(false);
            connectionGameObject.SetActive(true);
        }
        else
        {
            string errorMessage = Translation.GetTranslation("NonSuccessfulInscriptionMessage");
            //popupManager.ShowMessage($"erreur d'inscription {dto.ErrorType}", Color.red);
            popupManager.ShowMessage($"{errorMessage} {dto.ErrorType}", Color.red);
        }
    }
    
    private void UpdateMessage()
    {
        string successMessage = Translation.GetTranslation("SuccessfulInscriptionMessage");
        popupManager.ShowMessage(successMessage, Color.green);
        registrationGameObject.SetActive(false);
        connectionGameObject.SetActive(true);
    }
    
    private void OnEnable()
    {
        LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
    }

    private void OnDisable()
    {
        LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
    }
    
    private void OnLocaleChanged(UnityEngine.Localization.Locale locale)
    {
        UpdateMessage();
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
