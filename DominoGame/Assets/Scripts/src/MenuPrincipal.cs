using Assets.Scripts.src;
using System;
using System.Text.RegularExpressions;
using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuPrincipal : MonoBehaviour
{
    EventSystem system;

    public GameObject Main;
    public GameObject Connexion;
    public GameObject Inscription;

    public TMP_InputField PseudoInput;
    public TMP_InputField EmailInputInscription;
    public TMP_InputField BirthDateInput;
    public TMP_InputField LoginInputConnexion;
    public TMP_Text ErrorMessage;
    public Button SendInscription;
    public Button SendConnexion;
    private string previousValue = "";
    public PasswordInfo PasswordConnexion;
    public PasswordInfo PasswordInscription;
    public PasswordInfo PasswordRepeatInscription;

    public PopupManager Popup;

    public static bool ConnexionSuccess;

    // Start is called before the first frame update
    void Start()
    {
        Screen.fullScreen = true;
        SendConnexion.interactable = false;
        SendInscription.interactable = false;
        system = EventSystem.current;
        Client.EventHandler.RegistrationResponseEvent += RegistrationFeedBack;
    }

    private void RegistrationFeedBack(ResponseDto dto)
    {
        if (dto.OkResult)
        {
            Debug.Log("Registration successful !");
        }
        else
        {
            Debug.LogError($"Registration failed :( because of {dto.ErrorType}");
        }
    }

    private void OnDisable()
    {
        Client.EventHandler.RegistrationResponseEvent -= RegistrationFeedBack;
    }

    // Update is called once per frame
    private void Update()
    {
        InscriptionValidation();
        ConnexionValidation();
        TabOuMajTabPresse();
    }

    private void ConnexionValidation()
    {
        //Bouton connexion check valide
        if (!String.IsNullOrWhiteSpace(LoginInputConnexion.text) &&
           !String.IsNullOrWhiteSpace(PasswordConnexion.InputPassword.text)
           )
        {
            SendConnexion.interactable = true;
        }
        else
        {
            SendConnexion.interactable = false;
        }
    }

    private void InscriptionValidation()
    {
        //Bouton inscription check valide
        if (!String.IsNullOrWhiteSpace(EmailInputInscription.text) &&
           !String.IsNullOrWhiteSpace(PasswordInscription.InputPassword.text) &&
           !String.IsNullOrWhiteSpace(PasswordRepeatInscription.InputPassword.text) &&
           !String.IsNullOrWhiteSpace(PseudoInput.text) &&
           (BirthDateInput.text.Length == 10)
           )
        {
            //si les mots de passes sont identiques et l'email est valide
            if ((PasswordInscription.InputPassword.text == PasswordRepeatInscription.InputPassword.text) && (Regex.IsMatch(EmailInputInscription.text, @"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$")))
            {
                SendInscription.interactable = true;
            }
            else
            {
                SendInscription.interactable = false;
            }
        }
    }

    private void TabOuMajTabPresse()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            GameObject CurrentGameObject = system.currentSelectedGameObject;

            if (CurrentGameObject != null)
            {
                Selectable New = CurrentGameObject.GetComponent<Selectable>();
                if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
                {
                    New = New.FindSelectableOnUp();
                }
                else
                {
                    New = New.FindSelectableOnDown();
                }
                if (New != null)
                {
                    InputField Inputfield = New.GetComponent<InputField>();
                    if (Inputfield != null)
                        Inputfield.OnPointerClick(new PointerEventData(system));

                    system.SetSelectedGameObject(New.gameObject, new BaseEventData(system));
                }
            }
        }
    }

    public void ConnexionTransition()
    {
        // TODO : Ajouter les vérifications des informations
        ConnexionSuccess = true;
        SceneManager.LoadScene(1);
    }

    public void InscriptionTransition()
    {
        MessageFrame frame = MessageFrameHelper.RegistrationFrame(new RegistrationDto
        {
            Email = EmailInputInscription.text,
            Login = PseudoInput.text,
            Password = PasswordInscription.InputPassword.text
        });
        Client.Instance.AddToSendQueue(frame);
        Main.SetActive(false);
        Inscription.SetActive(false);
        Connexion.SetActive(true);
        Popup.ShowMessage("Inscription réussie", Color.green);
        ClearInscription();
    }

    public void Quit()
    {
        Application.Quit();
    }

    private void ClearInscription()
    {
        EmailInputInscription.text = "";
        PasswordInscription.InputPassword.text = "";
        PasswordRepeatInscription.InputPassword.text = "";
        PseudoInput.text = "";
        BirthDateInput.text = "";
    }

    public void DateFormat()
    {
        string input = BirthDateInput.text;
        if (!String.IsNullOrEmpty(input))
        {
            if (input.Length == 2 || input.Length == 5)
            {
                if (previousValue.Length < input.Length)
                {
                    input += "/";
                    BirthDateInput.text = input;
                    BirthDateInput.stringPosition = input.Length;
                }
                else
                {
                    input = input.Remove(input.Length - 1);
                    BirthDateInput.text = input;
                    BirthDateInput.stringPosition = input.Length;
                }
            }
        }
        previousValue = input;
    }
}
