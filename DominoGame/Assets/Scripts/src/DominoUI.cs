using NewModels;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DominoUI : MonoBehaviour
{
    public Domino DominoV;
    public void Onclick() //probleme car on peux cliquer pour les 2 joueurs. Le setInteractable est faux
    {

        ///////// RIGHT FIRST IN THE LIST
        List<Move> listRight = new List<Move>();
        List<Move> listLeft = new List<Move>();
        List<Move> listUp = new List<Move>();
        List<Move> listDown = new List<Move>();
        List<List<Move>> possibleMoves = GameSetUp.gameManager.placer.GetDominoPossibleMoves(DominoV); //un seul move possible par domino de chawque cote il faut que possibleMove devienne 1D

        

        listUp = possibleMoves[0]; // bouton a ajouter sur IHM
        Debug.Log("listUp");
        for (int i = 0;i< listUp.Count; i++)
        {
            //Debug.Log(GameSetUp.gameManager.placer.);
            Debug.Log("new position ["+listUp[i].Row+","+listUp[i].Col+"]");
        }
        listDown = possibleMoves[1]; //bouton a ajouter sur IHM
        listLeft = possibleMoves[2];
        listRight = possibleMoves[3];

        if (listRight.Count > 0)
        {
            GameObject.Find("Right" + GameSetUp.gameManager.CurrentPlayerIndex).GetComponent<Button>().interactable = true;
        }
        else
        {
            GameObject.Find("Right" + GameSetUp.gameManager.CurrentPlayerIndex).GetComponent<Button>().interactable = false;
        }
        if (listLeft.Count > 0)
        {
            GameObject.Find("Left" + GameSetUp.gameManager.CurrentPlayerIndex).GetComponent<Button>().interactable = true;
        }
        else
        {
            GameObject.Find("Left" + GameSetUp.gameManager.CurrentPlayerIndex).GetComponent<Button>().interactable = false;
        }

        ////used in DominoPlacement 
        DominoPlacement.dominoPress = DominoV;
    }
}
