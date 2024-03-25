using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Text.RegularExpressions;
using DominoCommon.com.domino.common.Scripts;
using UnityEngine.EventSystems;

public class MenuPrincipal : MonoBehaviour
{
    public TMP_InputField EmailInputInscription;
    public TMP_InputField PasswordInputInscription;
    public TMP_InputField PseudoInput;
    public TMP_InputField DateDeNaissanceInput;
    public TMP_InputField EmailInputConnexion;
    public TMP_InputField PasswordInputConnexion;
    public TMP_Text ErrorMessage;
    public Button SInscrire;
    public Button SeConnecter;
    public Button toggleShowPasswordInscription;
    public Button toggleShowPasswordConnexion;
    public Sprite SpriteShowPassword;
    public Sprite SpriteHidePassword;
    private string previousValue = "";
    private bool ShowPasswordConnexion;
    private bool ShowPasswordInscription;
    private Image ShowPasswordSpriteInscription;
    private Image ShowPasswordSpriteConnexion;
    private User UserI;
    EventSystem system;

    // Start is called before the first frame update
    void Start()
    {
        SInscrire.enabled= false;
        SeConnecter.enabled= false;
        ShowPasswordInscription = false;
        toggleShowPasswordInscription.onClick.AddListener(TogglePasswordVisibilityInscription);
        ShowPasswordSpriteInscription = toggleShowPasswordInscription.GetComponent<Image>();
        ShowPasswordConnexion = false;
        toggleShowPasswordConnexion.onClick.AddListener(TogglePasswordVisibilityConnexion);
        ShowPasswordSpriteConnexion = toggleShowPasswordConnexion.GetComponent<Image>();
        system = EventSystem.current;
    }

    // Update is called once per frame
    void Update()
    {
        InscriptionValide();
        ConnexionValide();
        TabOuMajTabPresse();
    }

    private void ConnexionValide()
    {
        //Bouton connexion check valide
        if (!String.IsNullOrWhiteSpace(EmailInputConnexion.text) &&
           !String.IsNullOrWhiteSpace(PasswordInputConnexion.text)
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
           !String.IsNullOrWhiteSpace(PasswordInputInscription.text) &&
           !String.IsNullOrWhiteSpace(PseudoInput.text) &&
           !String.IsNullOrWhiteSpace(DateDeNaissanceInput.text)
           )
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
    
    public void Inscripiton()
    {
        ClearInscription();
    }

    private void ClearInscription()
    {
        EmailInputInscription.text="";
        PasswordInputInscription.text="";
        PseudoInput.text = "";
        DateDeNaissanceInput.text = "";
    }

    public void DateFormat()
    {
        string input = DateDeNaissanceInput.text;
        if (!String.IsNullOrEmpty(input))
        {
            if ((input.Length == 2 || input.Length == 5) && previousValue.Length < input.Length)
            {
                input += "/";
                DateDeNaissanceInput.text = input;
                DateDeNaissanceInput.stringPosition = input.Length;
            }
        }
        previousValue = input;
    }

    public void TogglePasswordVisibilityInscription()
    {
        ShowPasswordInscription = !ShowPasswordInscription;
        if (ShowPasswordInscription)
        {
            PasswordInputInscription.contentType = TMP_InputField.ContentType.Standard;
            ShowPasswordSpriteInscription.sprite = SpriteShowPassword;
        }
        else
        {
            PasswordInputInscription.contentType = TMP_InputField.ContentType.Password;
            ShowPasswordSpriteInscription.sprite = SpriteHidePassword;
        }
        PasswordInputInscription.ForceLabelUpdate();
    }

    public void TogglePasswordVisibilityConnexion()
    {
        ShowPasswordConnexion = !ShowPasswordConnexion;
        if (ShowPasswordConnexion)
        {
            PasswordInputConnexion.contentType = TMP_InputField.ContentType.Standard;
            ShowPasswordSpriteConnexion.sprite = SpriteShowPassword;
        }
        else
        {
            PasswordInputConnexion.contentType = TMP_InputField.ContentType.Password;
            ShowPasswordSpriteConnexion.sprite = SpriteHidePassword;
        }
        PasswordInputConnexion.ForceLabelUpdate();
    }
}
