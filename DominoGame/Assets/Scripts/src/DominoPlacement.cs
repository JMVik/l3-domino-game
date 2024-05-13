using NewModels;
using System.Collections;
using TMPro;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UI;

public class DominoPlacement : MonoBehaviour //TODO : Refactoring once finish
{
    public static Domino dominoPress;
    public static Vector3 positionLeft;
    public static Vector3 positionRight;
    public static string CurrentDirectionLeft;
    public static string CurrentDirectionRight;
    public string Side;

    public void PlaceLeft()
    {
        Vector3 rotation = new Vector3(0, 0, 90);

        if (dominoPress.Side1 == dominoPress.Side2)
        {
            rotation = new Vector3(0, 0, 0);
            if (Side == "Left")
            {
                positionLeft += new Vector3(-110, 0, 0);
                GameSetUp.LastDominoLeftDouble = true;
            }
            else if (Side == "Right")
            {
                positionRight += new Vector3(-110, 0, 0);
                GameSetUp.LastDominoRightDouble = true;
            }
            GameSetUp.BordsZoneDeJeu[2][0] -= GameSetUp.ZoneDeJeu.transform.localScale[0] * 110f;
        }
        else
        {
            if (GameSetUp.LastDominoLeftDouble && Side=="Left")
            {
                positionLeft += new Vector3(-110, 0, 0);
                GameSetUp.BordsZoneDeJeu[2][0] -= GameSetUp.ZoneDeJeu.transform.localScale[0] * 150f;
            }
            else if (GameSetUp.LastDominoRightDouble && Side == "Right")
            {
                positionRight += new Vector3(-110, 0, 0);
                GameSetUp.BordsZoneDeJeu[2][0] -= GameSetUp.ZoneDeJeu.transform.localScale[0] * 150f;
            }
            else
            {
                if (Side == "Left")
                {
                    if (CurrentDirectionLeft == "Left")
                        positionLeft += new Vector3(-150, 0, 0);
                    else if (CurrentDirectionLeft == "Up")
                        positionLeft += new Vector3(-36, 114, 0);
                    else if (CurrentDirectionLeft == "Down")
                        positionLeft += new Vector3(-36, -114, 0);
                    
                }
                else if (Side == "Right")
                {
                    if (CurrentDirectionRight == "Left")
                        positionRight += new Vector3(-150, 0, 0);
                    else if (CurrentDirectionRight == "Up")
                        positionRight += new Vector3(-36, 114, 0);
                    else if (CurrentDirectionRight == "Down")
                        positionRight += new Vector3(-36, -114, 0);
                    
                }
                GameSetUp.BordsZoneDeJeu[2][0] -= GameSetUp.ZoneDeJeu.transform.localScale[0] * 110f;
            }
            if (Side == "Left")
                GameSetUp.LastDominoLeftDouble = false;
            else if(Side == "Right")
                GameSetUp.LastDominoRightDouble = false;

        }
        if (Side == "Left")
            positionLeft += new Vector3(-4, 0, 0);
        else if (Side == "Right")
            positionRight += new Vector3(-4, 0, 0);
        GameSetUp.BordsZoneDeJeu[2][0] -= GameSetUp.ZoneDeJeu.transform.localScale[0] * 4f;
        if (Side == "Left")
        {
            CurrentDirectionLeft = "Left";
            Place(true, rotation, GameSetUp.gameManager.placer.GetDominoPossibleMoves(dominoPress)[0][2][0]);
        }
        else if (Side == "Right")
        {
            CurrentDirectionRight = "Left";
            Place(false, rotation, GameSetUp.gameManager.placer.GetDominoPossibleMoves(dominoPress)[1][2][0]); //TODO fix this
        }

    }

    public void PlaceRight()
    {
        Vector3 rotation = new Vector3(0, 0, 90);
        if (dominoPress.Side1 == dominoPress.Side2)
        {
            rotation = new Vector3(0, 0, 0);
            if (Side == "Left")
            {
                positionLeft += new Vector3(110, 0, 0);
                GameSetUp.LastDominoLeftDouble = true;
            }
            else if (Side == "Right")
            {
                positionRight += new Vector3(110, 0, 0);
                GameSetUp.LastDominoRightDouble = true;
            }
            GameSetUp.BordsZoneDeJeu[0][0] += GameSetUp.ZoneDeJeu.transform.localScale[0] * 110f;
        }
        else
        {
            if (GameSetUp.LastDominoLeftDouble && Side=="Left")
            {
                positionLeft += new Vector3(110, 0, 0);
                GameSetUp.BordsZoneDeJeu[0][0] -= GameSetUp.ZoneDeJeu.transform.localScale[0] * 150f;
            }
            else if (GameSetUp.LastDominoRightDouble && Side == "Right")
            {
                positionRight += new Vector3(110, 0, 0);
                GameSetUp.BordsZoneDeJeu[0][0] -= GameSetUp.ZoneDeJeu.transform.localScale[0] * 150f;
            }
            else
            {
                if (Side == "Left")
                {
                    if (CurrentDirectionLeft == "Right")
                        positionLeft += new Vector3(150, 0, 0);
                    else if (CurrentDirectionLeft == "Up")
                        positionLeft += new Vector3(36, 114, 0);
                    else if (CurrentDirectionLeft == "Down")
                        positionLeft += new Vector3(36, -114, 0);
                }
                else if (Side == "Right")
                {
                    if (CurrentDirectionRight == "Right")
                        positionRight += new Vector3(150, 0, 0);
                    else if (CurrentDirectionRight == "Up")
                        positionRight += new Vector3(36, 114, 0);
                    else if (CurrentDirectionRight == "Down")
                        positionRight += new Vector3(36, -114, 0);
                }
                GameSetUp.BordsZoneDeJeu[0][0] += GameSetUp.ZoneDeJeu.transform.localScale[0] * 110f;
            }
            if (Side == "Left")
                GameSetUp.LastDominoLeftDouble = false;
            else if (Side == "Right")
                GameSetUp.LastDominoRightDouble = false;

        }
        if (Side == "Left")
            positionLeft += new Vector3(4, 0, 0);
        else if (Side == "Right")
            positionRight += new Vector3(4, 0, 0);
        GameSetUp.BordsZoneDeJeu[0][0] += GameSetUp.ZoneDeJeu.transform.localScale[0] * 4f;
        if (Side == "Left")
        {
            CurrentDirectionLeft = "Right";
            Place(true, rotation, GameSetUp.gameManager.placer.GetDominoPossibleMoves(dominoPress)[0][3][0]);
        }
        else if (Side == "Right")
        {
            CurrentDirectionRight = "Right";
            Place(false, rotation, GameSetUp.gameManager.placer.GetDominoPossibleMoves(dominoPress)[1][3][0]); //TODO fix this
        }
        
    }

    public void PlaceUp()
    {
        Vector3 rotation = new Vector3(0, 0, 0);
        if (dominoPress.Side1 == dominoPress.Side2)
        {
            rotation = new Vector3(0, 0, 90);
            if (Side == "Left")
            {
                positionLeft += new Vector3(0, 110, 0);
                GameSetUp.LastDominoLeftDouble = true;
            }
            else if (Side == "Right")
            {
                positionRight += new Vector3(0, 110, 0);
                GameSetUp.LastDominoRightDouble = true;
            }
            GameSetUp.BordsZoneDeJeu[0][0] += GameSetUp.ZoneDeJeu.transform.localScale[0] * 110f;
        }
        else
        {
            if (GameSetUp.LastDominoLeftDouble && Side == "Left")
            {
                positionLeft += new Vector3(0, 110, 0);
                GameSetUp.BordsZoneDeJeu[2][0] -= GameSetUp.ZoneDeJeu.transform.localScale[0] * 150f;
            }
            else if (GameSetUp.LastDominoRightDouble && Side == "Right")
            {
                positionRight += new Vector3(0, 110, 0);
                GameSetUp.BordsZoneDeJeu[2][0] -= GameSetUp.ZoneDeJeu.transform.localScale[0] * 150f;
            }
            else
            {
                if (Side == "Left")
                {
                    if (CurrentDirectionLeft == "Up")
                        positionLeft += new Vector3(0, 150, 0);
                    else if (CurrentDirectionLeft == "Left")
                        positionLeft += new Vector3(-114, 36, 0);
                    else if (CurrentDirectionLeft == "Right")
                        positionLeft += new Vector3(114, 36, 0);
                }
                else if (Side == "Right")
                {
                    if (CurrentDirectionRight == "Up")
                        positionRight += new Vector3(0, 150, 0);
                    else if (CurrentDirectionRight == "Left")
                        positionRight += new Vector3(-114, 36, 0);
                    else if (CurrentDirectionRight == "Right")
                        positionRight += new Vector3(114, 36, 0);
                }
                GameSetUp.BordsZoneDeJeu[0][0] += GameSetUp.ZoneDeJeu.transform.localScale[0] * 110f;
            }
            if (Side == "Left")
                GameSetUp.LastDominoLeftDouble = false;
            else if (Side == "Right")
                GameSetUp.LastDominoRightDouble = false;

        }
        if (Side == "Left")
            positionLeft += new Vector3(0, 4, 0);
        else if (Side == "Right")
            positionRight += new Vector3(0, 4, 0);
        GameSetUp.BordsZoneDeJeu[0][0] += GameSetUp.ZoneDeJeu.transform.localScale[0] * 4f;
        if (Side == "Left")
        {
            CurrentDirectionLeft = "Up";
            Place(true, rotation, GameSetUp.gameManager.placer.GetDominoPossibleMoves(dominoPress)[0][1][0]);
        }
        else if (Side == "Right")
        {
            CurrentDirectionRight = "Up";
            Place(false, rotation, GameSetUp.gameManager.placer.GetDominoPossibleMoves(dominoPress)[1][1][0]);
        }
    }
    public void PlaceDown()
    {
        Vector3 rotation = new Vector3(0, 0, 0);
        if (dominoPress.Side1 == dominoPress.Side2)
        {
            rotation = new Vector3(0, 0, 90);
            if (Side == "Left")
            {
                positionLeft += new Vector3(0, -110, 0);
                GameSetUp.LastDominoLeftDouble = true;
            }
            else if (Side == "Right")
            {
                positionRight += new Vector3(0, -110, 0);
                GameSetUp.LastDominoRightDouble = true;
            }
            GameSetUp.BordsZoneDeJeu[0][0] += GameSetUp.ZoneDeJeu.transform.localScale[0] * 110f;
        }
        else
        {
            if (GameSetUp.LastDominoLeftDouble && Side == "Left")
            {
                positionLeft += new Vector3(0, -110, 0);
                GameSetUp.BordsZoneDeJeu[2][0] -= GameSetUp.ZoneDeJeu.transform.localScale[0] * 150f;
            }
            else if (GameSetUp.LastDominoRightDouble && Side == "Right")
            {
                positionRight += new Vector3(0, -110, 0);
                GameSetUp.BordsZoneDeJeu[2][0] -= GameSetUp.ZoneDeJeu.transform.localScale[0] * 150f;
            }
            else
            {
                if (Side == "Left")
                {
                    if (CurrentDirectionLeft == "Down")
                        positionLeft += new Vector3(0, -150, 0);
                    else if (CurrentDirectionLeft == "Left")
                        positionLeft += new Vector3(-114, -36, 0);
                    else if (CurrentDirectionLeft == "Right")
                        positionLeft += new Vector3(114, -36, 0);
                }
                else if (Side == "Right")
                {
                    if (CurrentDirectionRight == "Down")
                        positionRight += new Vector3(0, -150, 0);
                    else if (CurrentDirectionRight == "Left")
                        positionRight += new Vector3(-114, -36, 0);
                    else if (CurrentDirectionRight == "Right")
                        positionRight += new Vector3(114, -36, 0);
                }
                GameSetUp.BordsZoneDeJeu[0][0] += GameSetUp.ZoneDeJeu.transform.localScale[0] * 110f;
            }
            if (Side == "Left")
                GameSetUp.LastDominoLeftDouble = false;
            else if (Side == "Right")
                GameSetUp.LastDominoRightDouble = false;

        }
        if (Side == "Left")
            positionLeft += new Vector3(0, -4, 0);
        else if (Side == "Right")
            positionRight += new Vector3(0, -4, 0);
        GameSetUp.BordsZoneDeJeu[0][0] += GameSetUp.ZoneDeJeu.transform.localScale[0] * 4f;
        if (Side == "Left")
        {
            CurrentDirectionLeft = "Down";
            Place(true, rotation, GameSetUp.gameManager.placer.GetDominoPossibleMoves(dominoPress)[0][0][0]);
        }
        else if (Side == "Right")
        {
            CurrentDirectionRight = "Down";
            Place(false, rotation, GameSetUp.gameManager.placer.GetDominoPossibleMoves(dominoPress)[1][0][0]);
        }
    }
    public void Place(bool Left, Vector3 rotation, Move move)
    {
        GameSetUp.lastPlayer = GameSetUp.gameManager.CurrentPlayerIndex;
        GameSetUp.gameManager.placer.PlaceDomino(GameSetUp.gameManager.CurrentPlayer, move, Left);
        GameSetUp.RefreshDomino(dominoPress);
        GameSetUp.Turn((Left ? positionLeft : positionRight), rotation, dominoPress.ComponentName); 
        GameSetUp.gameManager.CallDisplayHandMethodEvent();
        GameObject.Find(dominoPress.ComponentName).GetComponent<Button>().interactable = false;
    }
}
