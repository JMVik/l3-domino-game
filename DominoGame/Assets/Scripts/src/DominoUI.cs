using DominoCommon.com.domino.common.Scripts.Models;
using NewModels;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DominoUI : MonoBehaviour
{
    public NDomino DominoV;

    public void Onclick()
    {
        List<int> listRight = new List<int>();
        List<int> listLeft = new List<int>();

        //listRight = GameSetUp.game.RightSideValidPlacement(DominoV);
        //listLeft = GameSetUp.game.LeftSideValidPlacement(DominoV);

        //if (listRight.Count > 0)
        //{
        //    GameObject.Find("Right" + GameSetUp.game.CurrentPlayer).GetComponent<Button>().interactable = true;
        //}
        //else
        //{
        //    GameObject.Find("Right" + GameSetUp.game.CurrentPlayer).GetComponent<Button>().interactable = false;
        //}
        //if (listLeft.Count > 0)
        //{
        //    GameObject.Find("Left" + GameSetUp.game.CurrentPlayer).GetComponent<Button>().interactable = true;
        //}
        //else
        //{
        //    GameObject.Find("Left" + GameSetUp.game.CurrentPlayer).GetComponent<Button>().interactable = false;
        //}

        ////used in DominoPlacement 
        //DominoPlacement.dominoPress = DominoV;
    }
}
