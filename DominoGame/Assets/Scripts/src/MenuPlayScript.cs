using System.Collections.Generic;
using System.IO;

using Assets.Scripts.src;

using TMPro;

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuPlayScript : MonoBehaviour
{
    public TMP_Dropdown Country;
    public TMP_InputField PseudoInput;
    public string AppliedNationality;
    public string AppliedPseudo;
    private float ScrollSpeed = 50.0f;

    public GameObject LoadingScreenPanel;
    public LoadingScreen LoadScene;
    public PopupManager PopupMenu;
    public PopupManager PopupListLobby;
    public PopupManager PopupLobby;

    private void Start()
    {
        //if (MenuPrincipal.ConnectionSucess)
        //{
        //    PopupMenu.ShowMessage("Connexion réussie", Color.green);
        //    MenuPrincipal.ConnectionSucess = false;
        //}
        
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

    public void CreateLobbyPopup()
    {
        PopupLobby.ShowMessage("Salon créé !", Color.green);
    }

    public void JoinLobbyPopup()
    {
        PopupLobby.ShowMessage("Salon rejoint !", Color.green);
    }

    public void QuitLobbyPopup()
    {
        PopupListLobby.ShowMessage("Salon quitté !", Color.green);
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
