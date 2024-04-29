using DominoCommon.com.domino.common.Scripts.Enums;
using DominoCommon.com.domino.common.Scripts.Models;
using NewModels;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DominoPlacement : MonoBehaviour
{
    public static Domino dominoPress;
    public static Vector3 positionLeft;
    public static Vector3 positionRight;

    public void PlaceLeft()
    {
        Vector3 rotation = new Vector3(0, 0, 90);
        
       
        if (dominoPress.Side1 == dominoPress.Side2) {
            rotation = new Vector3(0, 0, 0);
            positionLeft += new Vector3(-110, 0, 0);
            GameSetUp.LastDominoLeftDouble = true;
            GameSetUp.BordsZoneDeJeu[2][0] -= GameSetUp.ZoneDeJeu.transform.localScale[0] * 110f;
        }
        else {
            if (GameSetUp.LastDominoLeftDouble) {
                positionLeft += new Vector3(-110, 0, 0);
                GameSetUp.BordsZoneDeJeu[2][0] -= GameSetUp.ZoneDeJeu.transform.localScale[0] * 150f;
            }
            else {
                positionLeft += new Vector3(-150, 0, 0);
                GameSetUp.BordsZoneDeJeu[2][0] -= GameSetUp.ZoneDeJeu.transform.localScale[0] * 110f;
            }
            GameSetUp.LastDominoLeftDouble = false;
        }
        positionLeft += new Vector3(-4, 0, 0);
        GameSetUp.BordsZoneDeJeu[2][0] -= GameSetUp.ZoneDeJeu.transform.localScale[0] * 4f;
        Place(true, rotation, GameSetUp.gameManager.placer.GetDominoPossibleMoves(dominoPress)[2][0]);

    }

    public void PlaceRight()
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
        Place(false, rotation, GameSetUp.gameManager.placer.GetDominoPossibleMoves(dominoPress)[3][0]);

    }

    public void Place(bool Left, Vector3 rotation,Move move)
    {
        GameSetUp.lastPlayer = GameSetUp.gameManager.CurrentPlayerIndex;
        //GameSetUp.game.DominoPlayed(dominoPress, (Left ? PlacementSide.Left : PlacementSide.Right)); Je vois apres
        GameSetUp.gameManager.placer.PlaceDomino(GameSetUp.gameManager.CurrentPlayer,move);
        GameSetUp.RefreshDomino(dominoPress);
        GameSetUp.Turn((Left ? positionLeft : positionRight), rotation, dominoPress.ComponentName);
        /*if (GameSetUp.game.FindWinner() != -1)
        {
            StartCoroutine(ShowMessageForDuration("Player " + (GameSetUp.game.FindWinner() + 1) + " won!"));
            GameSetUp.game.CurrentPlayer = -1;
            GameSetUp.SetInteractable();
        }
        else if (GameSetUp.game.PlayerBlocked())
        {
            StartCoroutine(ShowMessageForDuration("Player " + (GameSetUp.game.CurrentPlayer + 1) + " blocked!"));
            GameSetUp.game.SetCurrentPlayer();

            GameSetUp.SetInteractable();
        }*/
    }

    IEnumerator ShowMessageForDuration(string text)
    {
        Color newColor = GameSetUp.DisplayMessage.GetComponent<Image>().color;
        newColor.a = 255;
        GameSetUp.DisplayMessage.GetComponent<Image>().color = newColor;
        TextMeshProUGUI textMeshProComponent = GameSetUp.DisplayMessage.GetComponentInChildren<TextMeshProUGUI>();
        textMeshProComponent.text = text;
        yield return new WaitForSeconds(2f);
        textMeshProComponent.text = "";// Hide the text after the duration
        newColor.a = 0;
        GameSetUp.DisplayMessage.GetComponent<Image>().color = newColor;
    }
}
