using NewModels;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DominoPlacement : MonoBehaviour //TODO : Refactoring once finish
{
    public static Domino dominoPress;
    public static Vector3 positionLeft;
    public static Vector3 positionRight;
    public string Side;

    public void PlaceLeft()
    {
        Vector3 rotation = new Vector3(0, 0, 90);

        if (dominoPress.Side1 == dominoPress.Side2)
        {
            rotation = new Vector3(0, 0, 0);
            if(Side=="Left")
                positionLeft += new Vector3(-110, 0, 0);
            else if(Side=="Right")
                positionRight += new Vector3(-110, 0, 0);
            GameSetUp.LastDominoLeftDouble = true;
            GameSetUp.BordsZoneDeJeu[2][0] -= GameSetUp.ZoneDeJeu.transform.localScale[0] * 110f;
        }
        else
        {
            if (GameSetUp.LastDominoLeftDouble)
            {
                if (Side == "Left")
                    positionLeft += new Vector3(-110, 0, 0);
                else if (Side == "Right")
                    positionRight += new Vector3(-110, 0, 0);
                GameSetUp.BordsZoneDeJeu[2][0] -= GameSetUp.ZoneDeJeu.transform.localScale[0] * 150f;
            }
            else
            {
                if (Side == "Left")
                    positionLeft += new Vector3(-150, 0, 0);
                else if (Side == "Right")
                    positionRight += new Vector3(-150, 0, 0);
                GameSetUp.BordsZoneDeJeu[2][0] -= GameSetUp.ZoneDeJeu.transform.localScale[0] * 110f;
            }
            GameSetUp.LastDominoLeftDouble = false;
        }
        if (Side == "Left")
            positionLeft += new Vector3(-4, 0, 0);
        else if (Side == "Right")
            positionRight += new Vector3(-4, 0, 0);
        GameSetUp.BordsZoneDeJeu[2][0] -= GameSetUp.ZoneDeJeu.transform.localScale[0] * 4f;
        if (Side == "Left")
            Place(true, rotation, GameSetUp.gameManager.placer.GetDominoPossibleMoves(dominoPress)[0][2][0]);
        else if (Side == "Right")
            Place(false, rotation, GameSetUp.gameManager.placer.GetDominoPossibleMoves(dominoPress)[1][2][0]); //TODO fix this

    }

    public void PlaceRight()
    {
        Vector3 rotation = new Vector3(0, 0, 90);
        if (dominoPress.Side1 == dominoPress.Side2)
        {
            rotation = new Vector3(0, 0, 0);
            if (Side == "Left")
                positionLeft += new Vector3(110, 0, 0);
            else if (Side == "Right")
                positionRight += new Vector3(110, 0, 0);
            GameSetUp.LastDominoRightDouble = true;
            GameSetUp.BordsZoneDeJeu[0][0] += GameSetUp.ZoneDeJeu.transform.localScale[0] * 110f;
        }
        else
        {
            if (GameSetUp.LastDominoRightDouble)
            {
                if (Side == "Left")
                    positionLeft += new Vector3(110, 0, 0);
                else if (Side == "Right")
                    positionRight += new Vector3(110, 0, 0);
                GameSetUp.BordsZoneDeJeu[0][0] += GameSetUp.ZoneDeJeu.transform.localScale[0] * 150f;
            }
            else
            {
                if (Side == "Left")
                    positionLeft += new Vector3(150, 0, 0);
                else if (Side == "Right")
                    positionRight += new Vector3(150, 0, 0);
                GameSetUp.BordsZoneDeJeu[0][0] += GameSetUp.ZoneDeJeu.transform.localScale[0] * 110f;
            }
            GameSetUp.LastDominoRightDouble = false;
        }
        if (Side == "Left")
            positionLeft += new Vector3(4, 0, 0);
        else if (Side == "Right")
            positionRight += new Vector3(4, 0, 0);
        GameSetUp.BordsZoneDeJeu[0][0] += GameSetUp.ZoneDeJeu.transform.localScale[0] * 4f;
        if (Side == "Left")
            Place(true, rotation, GameSetUp.gameManager.placer.GetDominoPossibleMoves(dominoPress)[0][3][0]);
        else if (Side == "Right")
            Place(false, rotation, GameSetUp.gameManager.placer.GetDominoPossibleMoves(dominoPress)[1][3][0]); //TODO fix this
    }

    public void PlaceUp()
    {
        Vector3 rotation = new Vector3(0, 0, 0);
        if (dominoPress.Side1 == dominoPress.Side2)
        {
            rotation = new Vector3(0, 0, 0);
            positionRight += new Vector3(110, 0, 0);
            GameSetUp.LastDominoRightDouble = true;
            GameSetUp.BordsZoneDeJeu[0][0] += GameSetUp.ZoneDeJeu.transform.localScale[0] * 110f;
        }
        else
        {
            if (GameSetUp.LastDominoRightDouble)
            {
                positionRight += new Vector3(110, 0, 0);
                GameSetUp.BordsZoneDeJeu[0][0] += GameSetUp.ZoneDeJeu.transform.localScale[0] * 150f;
            }
            else
            {
                positionRight += new Vector3(150, 0, 0);
                GameSetUp.BordsZoneDeJeu[0][0] += GameSetUp.ZoneDeJeu.transform.localScale[0] * 110f;
            }
            GameSetUp.LastDominoRightDouble = false;
        }
        positionRight += new Vector3(4, 0, 0);
        GameSetUp.BordsZoneDeJeu[0][0] += GameSetUp.ZoneDeJeu.transform.localScale[0] * 4f;
        if (Side == "Left")
            Place(true, rotation, GameSetUp.gameManager.placer.GetDominoPossibleMoves(dominoPress)[0][1][0]);
        else if (Side == "Right")
            Place(false, rotation, GameSetUp.gameManager.placer.GetDominoPossibleMoves(dominoPress)[1][1][0]);
    }
    public void PlaceDown()
    {
        Vector3 rotation = new Vector3(0, 0, 90);
        if (dominoPress.Side1 == dominoPress.Side2)
        {
            rotation = new Vector3(0, 0, 0);
            positionRight += new Vector3(110, 0, 0);
            GameSetUp.LastDominoRightDouble = true;
            GameSetUp.BordsZoneDeJeu[0][0] += GameSetUp.ZoneDeJeu.transform.localScale[0] * 110f;
        }
        else
        {
            if (GameSetUp.LastDominoRightDouble)
            {
                positionRight += new Vector3(110, 0, 0);
                GameSetUp.BordsZoneDeJeu[0][0] += GameSetUp.ZoneDeJeu.transform.localScale[0] * 150f;
            }
            else
            {
                positionRight += new Vector3(150, 0, 0);
                GameSetUp.BordsZoneDeJeu[0][0] += GameSetUp.ZoneDeJeu.transform.localScale[0] * 110f;
            }
            GameSetUp.LastDominoRightDouble = false;
        }
        positionRight += new Vector3(4, 0, 0);
        GameSetUp.BordsZoneDeJeu[0][0] += GameSetUp.ZoneDeJeu.transform.localScale[0] * 4f;
        if (Side == "Left")
            Place(true, rotation, GameSetUp.gameManager.placer.GetDominoPossibleMoves(dominoPress)[0][0][0]);
        else if (Side == "Right")
            Place(false, rotation, GameSetUp.gameManager.placer.GetDominoPossibleMoves(dominoPress)[1][0][0]);
    }
    public void Place(bool Left, Vector3 rotation, Move move)
    {
        GameSetUp.lastPlayer = GameSetUp.gameManager.CurrentPlayerIndex;
        GameSetUp.gameManager.placer.PlaceDomino(GameSetUp.gameManager.CurrentPlayer, move, Left);
        GameSetUp.RefreshDomino(dominoPress);
        GameSetUp.Turn((Left ? positionLeft : positionRight), rotation, dominoPress.ComponentName);
        GameObject.Find(dominoPress.ComponentName).GetComponent<Button>().interactable = false;
    }
}
