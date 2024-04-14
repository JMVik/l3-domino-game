using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Assets.Scripts.src;

public class MenuPlayScript : MonoBehaviour
{
    public TMP_Dropdown Country;
    public TMP_InputField PseudoInput;
    public string AppliedNationality;
    public string AppliedPseudo;
    private float ScrollSpeed = 50.0f;

    public GameObject LoadingScreenPanel;
    public LoadingScreen LoadScene;
    public PopupManager Popup;

    public void Start()
    {
        if (MenuPrincipal.ConnexionSuccess)
        {
            Debug.Log("test");
            Popup.ShowMessage("Connexion réussie", Color.green);
            MenuPrincipal.ConnexionSuccess = false;
        }
        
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
        LoadingScreenPanel.SetActive(true);
        LoadScene.LoadingScreenFunction(); 
    }

    public void Quitter()
    {
        Application.Quit();
    }
}
