using NewModels;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DominoUI : MonoBehaviour
{
    public NDomino DominoV;
    //public DominoPlacer DominoPlacer;
    
    public void Onclick()
    {
        Debug.Log(GameSetUp.gameManager.CurrentPlayer.Hand.Count);
        //GameSetUp.gameManager.ShowPossibleMoves(GameSetUp.gameManager.CurrentPlayer);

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
            GameObject.Find("Right" + GameSetUp.game.CurrentPlayer).GetComponent<Button>().interactable = true;
        }
        else
        {
            GameObject.Find("Right" + GameSetUp.game.CurrentPlayer).GetComponent<Button>().interactable = false;
        }
        if (listLeft.Count > 0)
        {
            GameObject.Find("Left" + GameSetUp.game.CurrentPlayer).GetComponent<Button>().interactable = true;
        }
        else
        {
            GameObject.Find("Left" + GameSetUp.game.CurrentPlayer).GetComponent<Button>().interactable = false;
        }

        ////used in DominoPlacement 
        DominoPlacement.dominoPress = DominoV;

        //GameSetUp.gameManager.ShowPossibleMoves(GameSetUp.game.ListOfPlayer[GameSetUp.game.CurrentPlayer]);
    }
}
