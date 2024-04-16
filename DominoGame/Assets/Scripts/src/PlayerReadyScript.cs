using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerReadyScript : MonoBehaviour
{
    public GameObject ReadyCheck; // pour le moment, a faire
    public Button Pret;
    private bool Clicked=false;
    public TextMeshProUGUI ButtonText;
    public TextMeshProUGUI NumberPlayersReady;
    private int nbPlayersReady = 0;
    void Start()
    {
        NumberPlayersReady.text = nbPlayersReady.ToString() + " / 2";// + GameSetUp.game.ListOfPlayer.Count;
    }
    public void OnClickReady()

    {

        if (Clicked==false)
        {
            ReadyCheck.SetActive(true);
            Color nouv = new Color(96f / 255f, 42f / 255f, 41f / 255f);
            ColorBlock colors = Pret.colors;
            colors.selectedColor = nouv;
            Pret.colors = colors;
            //Pret.GetComponent<Image>().color = nouv;
            ButtonText.text = "pas pret";
            ButtonText.color = Color.white;
            Clicked = true;
            nbPlayersReady++;
        }
        else
        {
            ReadyCheck.SetActive(false);
            ColorBlock colors = Pret.colors;
            colors.selectedColor = Color.white;
            Pret.colors = colors;
            ButtonText.color = Color.black;
            ButtonText.text = "pret";
            Clicked = false;
            nbPlayersReady--;
        }
        NumberPlayersReady.text = nbPlayersReady + " / 2";
    }
}
