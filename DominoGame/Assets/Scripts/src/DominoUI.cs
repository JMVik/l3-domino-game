using NewModels;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class DominoUI : MonoBehaviour
{
    public Domino DominoV;
    //public DominoPlacer DominoPlacer;
    private GameObject PlacementButtonsL;
    private GameObject UpL;
    private GameObject DownL;
    private GameObject LeftL;
    private GameObject RightL;
    private GameObject PlacementButtonsR;
    private GameObject UpR;
    private GameObject DownR;
    private GameObject LeftR;
    private GameObject RightR;

    public void Onclick() //probleme car on peux cliquer pour les 2 joueurs. Le setInteractable est faux
    {
        PlacementButtonsL = Resources.FindObjectsOfTypeAll<GameObject>()
            .FirstOrDefault(go => go.name == "PlacementButtonsL");
        UpL= Resources.FindObjectsOfTypeAll<GameObject>()
            .FirstOrDefault(go => go.name == "UpL");
        DownL= Resources.FindObjectsOfTypeAll<GameObject>()
            .FirstOrDefault(go => go.name == "DownL");
        LeftL = Resources.FindObjectsOfTypeAll<GameObject>()
            .FirstOrDefault(go => go.name == "LeftL");
        RightL = Resources.FindObjectsOfTypeAll<GameObject>()
            .FirstOrDefault(go => go.name == "RightL");
        PlacementButtonsR = Resources.FindObjectsOfTypeAll<GameObject>()
            .FirstOrDefault(go => go.name == "PlacementButtonsR");
        UpR = Resources.FindObjectsOfTypeAll<GameObject>()
            .FirstOrDefault(go => go.name == "UpR");
        DownR = Resources.FindObjectsOfTypeAll<GameObject>()
            .FirstOrDefault(go => go.name == "DownR");
        LeftR = Resources.FindObjectsOfTypeAll<GameObject>()
            .FirstOrDefault(go => go.name == "LeftR");
        RightR = Resources.FindObjectsOfTypeAll<GameObject>()
            .FirstOrDefault(go => go.name == "RightR");

        List<Move> listRight = new List<Move>();
        List<Move> listLeft = new List<Move>();
        List<Move> listUp = new List<Move>();
        List<Move> listDown = new List<Move>();
        List<List<Move>> possibleMoves = GameSetUp.gameManager.placer.GetDominoPossibleMoves(DominoV); //un seul move possible par domino de chawque cote il faut que possibleMove devienne 1D

        listUp = possibleMoves[0]; 
        listDown = possibleMoves[1];
        listLeft = possibleMoves[2];
        listRight = possibleMoves[3];
        
        PlacementButtonsL.SetActive(true);
        PlacementButtonsL.transform.localPosition = DominoPlacement.positionLeft+new Vector3(-50,0,0);
        SetActiveGameObject(UpL,UpR, listUp);

        SetActiveGameObject(DownL,DownR, listDown);

        SetActiveGameObject(LeftL,LeftR, listLeft);

        SetActiveGameObject(RightL,RightR, listRight);

        ////used in DominoPlacement 
        DominoPlacement.dominoPress = DominoV;
    }

    private void SetActiveGameObject(GameObject goL,GameObject goR,List<Move> list)
    {
        //if(list.Count > 0)
        //{
        //   if (list[0].Count)
        //    goL.SetActivSe(true);
        //}
        //else
        //{
        //   goL.SetActive(false);
        //}
    }
}
