using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Text.RegularExpressions;
using DominoCommon.com.domino.common;
using System.Net;
using System.Net.Sockets;
using System.IO;

public class MenuPlayScript : MonoBehaviour
{
    public TMP_Dropdown Country;
    public TMP_InputField PseudoInput;
    public string AppliedNationality;
    public string AppliedPseudo;
    public Parametres parametres;
    private float ScrollSpeed = 50.0f;

    public void Start()
    {
        // Valeur de la vitesse de défilement
        Country.transform.Find("Template").GetComponent<ScrollRect>().scrollSensitivity = ScrollSpeed;

        // Remplir les options de la combobox
        Country.AddOptions(new List<string>(File.ReadAllLines(Path.Combine(Application.streamingAssetsPath, "countries.txt"))));

        // TODO : Récupérer les informations d'utilisateur utilisé dans la BDD
        AppliedPseudo = "Pseudo";
        AppliedNationality = "Non spécifiée";
    }

    public void AppliquerProfil()
    {
        AppliedNationality = Country.options[Country.value].text;
        AppliedPseudo = PseudoInput.text;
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
}
