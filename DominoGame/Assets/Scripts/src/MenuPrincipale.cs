using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Text.RegularExpressions;

public class MenuPrincipale : MonoBehaviour
{
    public TMP_InputField EmailInput;
    public TMP_InputField PasswordInput;
    public TMP_InputField PseudoInput;
    public TMP_InputField DateDeNaissanceInput;
    public TMP_Text ErrorMessage;
    public Button SInscrire;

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
        }
    }

    public void Connexion()
    {
        SceneManager.LoadScene(1);
    }
    
    public void Inscription()
    {
        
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
        if (!String.IsNullOrEmpty(DateDeNaissanceInput.text))
        {
            string input = DateDeNaissanceInput.text;
            // Check if the input matches the pattern of either two or four characters
            if (Regex.IsMatch(input, @"^\d{2}$") || Regex.IsMatch(input, @"^\d{4}$"))
            {
                // Append a slash to the input
                input += "/";
                // Update the input field's text
                DateDeNaissanceInput.text = input;
                // Set the caret position to the end
                DateDeNaissanceInput.caretPosition=input.Length;
            }

        }
    }
}
