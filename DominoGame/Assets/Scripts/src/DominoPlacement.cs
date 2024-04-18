using DominoCommon.com.domino.common.Scripts.Enums;
using DominoCommon.com.domino.common.Scripts.Models;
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
        GameSetUp.lastPlayer = GameSetUp.game.CurrentPlayer;
        GameSetUp.game.DominoPlayed(dominoPress, PlacementSide.Left);
        GameSetUp.RefreshDomino(dominoPress);
        GameSetUp.Turn(positionLeft, new Vector3(0, 0, 90), dominoPress.ComponentName);
        if (GameSetUp.game.FindWinner() != -1)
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
        }
        positionLeft += new Vector3(-154, 0, 0);
        GameSetUp.BordsZoneDeJeu[2] -= GameSetUp.ZoneDeJeu.transform.localScale[0] * 154;
    }

    public void PlaceRight()
    {
        GameSetUp.lastPlayer = GameSetUp.game.CurrentPlayer;
        GameSetUp.game.DominoPlayed(dominoPress, PlacementSide.Right);
        GameSetUp.RefreshDomino(dominoPress);
        GameSetUp.Turn(positionRight, new Vector3(0, 0, 90), dominoPress.ComponentName);
        if (GameSetUp.game.FindWinner() != -1)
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
        }
        positionRight += new Vector3(154, 0, 0);
        GameSetUp.BordsZoneDeJeu[0] += GameSetUp.ZoneDeJeu.transform.localScale[0] * 154;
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
