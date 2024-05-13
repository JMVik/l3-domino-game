using NewModels;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class DominoUI : MonoBehaviour //TODO refactoring once finish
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

        List<Move> listRightR = new List<Move>();
        List<Move> listLeftR = new List<Move>();
        List<Move> listUpR = new List<Move>();
        List<Move> listDownR = new List<Move>();
        List<Move> listRightL = new List<Move>();
        List<Move> listLeftL = new List<Move>();
        List<Move> listUpL = new List<Move>();
        List<Move> listDownL = new List<Move>();
        List<List<List<Move>>> possibleMoves = GameSetUp.gameManager.placer.GetDominoPossibleMoves(DominoV); //un seul move possible par domino de chawque cote il faut que possibleMove devienne 1D

        listUpL = possibleMoves[0][1]; // bouton a ajouter sur IHM
        listDownL = possibleMoves[0][0]; //bouton a ajouter sur IHM
        listLeftL = possibleMoves[0][2];
        listRightL = possibleMoves[0][3];

        listUpR = possibleMoves[1][1]; // bouton a ajouter sur IHM
        listDownR = possibleMoves[1][0]; //bouton a ajouter sur IHM
        listLeftR = possibleMoves[1][2];
        listRightR = possibleMoves[1][3];

        if (DominoPlacement.CurrentDirectionLeft == "Left")
            PlacementButtonsL.transform.localPosition = DominoPlacement.positionLeft+new Vector3(-100,0,0);
        else if (DominoPlacement.CurrentDirectionLeft == "Right")
            PlacementButtonsL.transform.localPosition = DominoPlacement.positionLeft + new Vector3(100, 0, 0);
        else if (DominoPlacement.CurrentDirectionLeft == "Up")
            PlacementButtonsL.transform.localPosition = DominoPlacement.positionLeft + new Vector3(0, 100, 0);
        else if (DominoPlacement.CurrentDirectionLeft == "Down")
            PlacementButtonsL.transform.localPosition = DominoPlacement.positionLeft + new Vector3(0, -100, 0);
        
        if (DominoPlacement.CurrentDirectionRight == "Left")
            PlacementButtonsR.transform.localPosition = DominoPlacement.positionRight + new Vector3(-100, 0, 0);
        else if (DominoPlacement.CurrentDirectionRight == "Right")
            PlacementButtonsR.transform.localPosition = DominoPlacement.positionRight + new Vector3(100, 0, 0);
        else if (DominoPlacement.CurrentDirectionRight == "Up")
            PlacementButtonsR.transform.localPosition = DominoPlacement.positionRight + new Vector3(0, 100, 0);
        else if (DominoPlacement.CurrentDirectionRight == "Down")
            PlacementButtonsR.transform.localPosition = DominoPlacement.positionRight + new Vector3(0, -100, 0);
        SetActivePlacementButtons(LeftL,RightL,UpL,DownL, 
            listLeftL,listRightL,listUpL,listDownL);
        SetActivePlacementButtons(LeftR, RightR, UpR, DownR,
            listLeftR, listRightR, listUpR, listDownR);

        ////used in DominoPlacement 
        DominoPlacement.dominoPress = DominoV;
        //Debug.Log(DominoV.Side1);
    }

    private void SetActivePlacementButtons(GameObject goL,GameObject goR,GameObject goU,GameObject goD,
        List<Move> listL, List<Move> listR, List<Move> listU, List<Move> listD)
    {
        if (listL.Count > 0)
        {
            goL.SetActive(true);
            goL.GetComponent<Button>().interactable = true;
        }
        else
        {
            goL.GetComponent<Button>().interactable = false;
            goL.SetActive(false);
        }
        if (listR.Count>0)
        {
            goR.SetActive(true);
            goR.GetComponent<Button>().interactable = true;
        }
        else
        {
            goR.GetComponent<Button>().interactable = false;
            goR.SetActive(false);
        }
        if (listU.Count>0)
        {
            goU.SetActive(true);
            goU.GetComponent<Button>().interactable = true;
        }
        else
        {
            goU.GetComponent<Button>().interactable = false;
            goU.SetActive(false);
        }
        if (listD.Count>0)
        {
            goD.SetActive(true);
            goD.GetComponent<Button>().interactable = true;
        }
        else
        {
            goD.GetComponent<Button>().interactable = false;
            goD.SetActive(false);
        }
    }
}
