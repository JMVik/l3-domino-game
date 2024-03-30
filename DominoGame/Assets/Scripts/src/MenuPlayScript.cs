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
    public TMP_Dropdown Resolution;
    public TMP_Dropdown Fenetre;
    public TMP_Dropdown Pays;

    public void Start()
    {
        Pays.transform.Find("Template").GetComponent<ScrollRect>().scrollSensitivity = 50.0f; // Valeur de la vitesse de défilement

        // Remplir les options de la combobox
        Pays.AddOptions(new List<string>(File.ReadAllLines(Path.Combine(Application.streamingAssetsPath, "countries.txt"))));
    }

    public void AppliquerParametres()
    {
        switch (Resolution.value)
        {
            case 0:
                Screen.SetResolution(1920, 1080, true);
                break;
            case 1:
                Screen.SetResolution(1600, 900, true);
                break;
            case 2:
                Screen.SetResolution(1366, 768, true);
                break;
            case 3:
                Screen.SetResolution(1280, 800, true);
                break;
            case 4:
                Screen.SetResolution(1024, 720, true);
                break;
            case 5:
                Screen.SetResolution(1024, 768, true);
                break;
        }
        switch (Fenetre.value)
        {
            case 0:
                Screen.fullScreen = true;
                break;
            case 1:
            case 2:
                Screen.fullScreen = false;
                break;
        }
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
