using DominoCommon.com.domino.common.Scripts;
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
    public TMP_InputField PseudoInput;
    public TMP_InputField EmailInputInscription;
    public TMP_InputField DateDeNaissanceInput;
    public TMP_InputField LoginInputConnexion;
    public TMP_Text ErrorMessage;
    public Button SInscrire;
    public Button SeConnecter;
    private string previousValue = "";
    private User UserI;
    EventSystem system;
    public PasswordInfo PasswordConnexion;
    public PasswordInfo PasswordInscription;
    public PasswordInfo PasswordRepeatInscription;

    private void Start()
    {
        Screen.fullScreen = true;
        SeConnecter.enabled = false;
        SInscrire.enabled = false;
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
        InscriptionValide();
        ConnexionValide();
        TabOuMajTabPresse();
    }

    private void ConnexionValide()
    {
        //Bouton connexion check valide
        if (!String.IsNullOrWhiteSpace(LoginInputConnexion.text) &&
           !String.IsNullOrWhiteSpace(PasswordConnexion.InputPassword.text)
           )
        {
            SeConnecter.GetComponent<Image>().color = new Color(100f / 255f, 255f / 255f, 142f / 255f);
            SeConnecter.enabled = true;
        }
        else
        {
            SeConnecter.GetComponent<Image>().color = new Color(170f / 255f, 170f / 255f, 170f / 255f);
            SeConnecter.enabled = false;
        }
    }

    private void InscriptionValide()
    {
        //Bouton inscription check valide
        if (!String.IsNullOrWhiteSpace(EmailInputInscription.text) &&
           !String.IsNullOrWhiteSpace(PasswordInscription.InputPassword.text) &&
           !String.IsNullOrWhiteSpace(PasswordRepeatInscription.InputPassword.text) &&
           !String.IsNullOrWhiteSpace(PseudoInput.text) &&
           (DateDeNaissanceInput.text.Length == 10)
           )
        {
            //si les mots de passes sont identiques et l'email est valide
            if ((PasswordInscription.InputPassword.text == PasswordRepeatInscription.InputPassword.text) && (Regex.IsMatch(EmailInputInscription.text, @"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$")))
            {
                SInscrire.GetComponent<Image>().color = new Color(100f / 255f, 255f / 255f, 142f / 255f);
                SInscrire.enabled = true;
            }

            else
            {
                SInscrire.GetComponent<Image>().color = new Color(170f / 255f, 170f / 255f, 170f / 255f);
                SInscrire.enabled = false;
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

    public void Connexion()
    {
        SceneManager.LoadScene(1);
    }

    public void Inscription()
    {
        MessageFrame frame = MessageFrameHelper.RegistrationFrame(new RegistrationDto
        {
            Email = EmailInputInscription.text,
            Login = PseudoInput.text,
            Password = PasswordInscription.InputPassword.text
        });
        Client.Instance.AddToSendQueue(frame);
        ClearInscription();
    }

    public void Quitter()
    {
        Application.Quit();
    }

    private void ClearInscription()
    {
        EmailInputInscription.text = "";
        PasswordInscription.InputPassword.text = "";
        PasswordRepeatInscription.InputPassword.text = "";
        PseudoInput.text = "";
        DateDeNaissanceInput.text = "";
    }

    public void DateFormat()
    {
        string input = DateDeNaissanceInput.text;
        if (!String.IsNullOrEmpty(input))
        {
            if (input.Length == 2 || input.Length == 5)
            {
                if (previousValue.Length < input.Length)
                {
                    input += "/";
                    DateDeNaissanceInput.text = input;
                    DateDeNaissanceInput.stringPosition = input.Length;
                }
                else
                {
                    input = input.Remove(input.Length - 1);
                    DateDeNaissanceInput.text = input;
                    DateDeNaissanceInput.stringPosition = input.Length;
                }
            }
        }
        previousValue = input;
    }
}
