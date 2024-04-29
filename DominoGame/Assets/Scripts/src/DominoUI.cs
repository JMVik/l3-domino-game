using NewModels;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DominoUI : MonoBehaviour
{
    public NDomino DominoV;
    //public DominoPlacer DominoPlacer;
    
    public void Onclick() //probleme car on peux cliquer pour les 2 joueurs. Le setInteractable est faux
    {
        List<Move> listRight = new List<Move>();
        List<Move> listLeft = new List<Move>();
        List<Move> listUp = new List<Move>();
        List<Move> listDown = new List<Move>();
        List<List<Move>> possibleMoves = GameSetUp.gameManager.placer.GetDominoPossibleMoves(DominoV);

        listUp = possibleMoves[0]; // a ajouter
        listDown = possibleMoves[1]; //a ajouter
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
        Debug.Log(DominoV);
    }
}
