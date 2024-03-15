using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Text.RegularExpressions;
//using DominoServer;

public class MenuPrincipale : MonoBehaviour
{
    public TMP_InputField EmailInput;
    public TMP_InputField PasswordInput;
    public TMP_InputField PseudoInput;
    public TMP_InputField DateDeNaissanceInput;
    public TMP_Text ErrorMessage;
    public Button SInscrire;
    private string previousValue = "";

    // Start is called before the first frame update
    void Start()
    {
        SInscrire.enabled= false;
    }

    // Update is called once per frame
    void Update()
    {
        if(!String.IsNullOrWhiteSpace(EmailInput.text) &&
           !String.IsNullOrWhiteSpace(PasswordInput.text) &&
           !String.IsNullOrWhiteSpace(PseudoInput.text) &&
           !String.IsNullOrWhiteSpace(DateDeNaissanceInput.text)
           ) 
        {
            SInscrire.GetComponent<Image>().color = new Color(100f / 255f, 255f / 255f, 142f / 255f);
            SInscrire.enabled = true;
        }
        else
        {
            SInscrire.GetComponent<Image>().color = new Color(170f/255f,170f/255f,170f/255f);
            SInscrire.enabled = false;
        }
    }

    public void Connexion()
    {
        SceneManager.LoadScene(1);
    }
    
    public void ClearInscription()
    {
        EmailInput.text="";
        PasswordInput.text="";
        PseudoInput.text = "";
        DateDeNaissanceInput.text = "";
}
    
    public void Deconnexion()
    {
        SceneManager.LoadScene(0);
    }

    public void Jouer()
    {
        SceneManager.LoadScene(2);
    }

    public void QuitterJeu()
    {
        SceneManager.LoadScene(1);
    }
    public void Quitter()
    {
        Application.Quit();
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
}
