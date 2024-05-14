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
    private float positionChangeDouble = 114f;
    private float borderChangeDouble = 60f;
    private float positionChangeSingle = 154f;
    private float borderChangeSingle = 100f;

    public void PlaceLeft()
    {
        Vector3 rotation = new Vector3(0, 0, 90);
        if (dominoPress.Side1 == dominoPress.Side2) {
            rotation = new Vector3(0, 0, 0);
            positionLeft += new Vector3(-positionChangeDouble, 0, 0);
            GameSetUp.BordsZoneDeJeu[2][0] -= GameSetUp.ZoneDeJeu.transform.localScale[0] * borderChangeDouble;
            GameSetUp.defaultBordsZoneDeJeu[2][0] -= borderChangeDouble;
            GameSetUp.LastDominoLeftDouble = true;
        }
        else {
            if (GameSetUp.LastDominoLeftDouble) {
                positionLeft += new Vector3(-positionChangeDouble, 0, 0);
                GameSetUp.BordsZoneDeJeu[2][0] -= GameSetUp.ZoneDeJeu.transform.localScale[0] * borderChangeDouble;
                GameSetUp.defaultBordsZoneDeJeu[2][0] -= borderChangeDouble;
            }
            else {
                positionLeft += new Vector3(-positionChangeSingle, 0, 0);
                GameSetUp.BordsZoneDeJeu[2][0] -= GameSetUp.ZoneDeJeu.transform.localScale[0] * borderChangeDouble;
                GameSetUp.defaultBordsZoneDeJeu[2][0] -= borderChangeDouble;
            }
            GameSetUp.LastDominoLeftDouble = false;
        }

        Place(true, rotation);
    }

    public void PlaceRight()
    {
        Vector3 rotation = new Vector3(0, 0, 90);
        if (dominoPress.Side1 == dominoPress.Side2)
        {
            rotation = new Vector3(0, 0, 0);
            positionRight += new Vector3(positionChangeDouble, 0, 0);
            GameSetUp.BordsZoneDeJeu[0][0] += GameSetUp.ZoneDeJeu.transform.localScale[0] * borderChangeDouble;
            GameSetUp.defaultBordsZoneDeJeu[0][0] += borderChangeDouble;
            GameSetUp.LastDominoRightDouble = true;
        }
        else
        {
            if (GameSetUp.LastDominoRightDouble)
            {
                positionRight += new Vector3(positionChangeDouble, 0, 0);
                GameSetUp.BordsZoneDeJeu[0][0] += GameSetUp.ZoneDeJeu.transform.localScale[0] * borderChangeDouble;
                GameSetUp.defaultBordsZoneDeJeu[0][0] += borderChangeDouble;
            }
            else
            {
                positionRight += new Vector3(positionChangeSingle, 0, 0);
                GameSetUp.BordsZoneDeJeu[0][0] += GameSetUp.ZoneDeJeu.transform.localScale[0] * borderChangeDouble;
                GameSetUp.defaultBordsZoneDeJeu[0][0] += borderChangeDouble;
            }
            GameSetUp.LastDominoRightDouble = false;
        }

        Place(false, rotation);
    }

    public void Place(bool Left, Vector3 rotation)
    {
        GameSetUp.lastPlayer = GameSetUp.game.CurrentPlayer;
        GameSetUp.game.DominoPlayed(dominoPress, (Left ? PlacementSide.Left : PlacementSide.Right));
        GameSetUp.RefreshDomino(dominoPress);
        GameSetUp.Turn((Left ? positionLeft : positionRight), rotation, dominoPress.ComponentName);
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
