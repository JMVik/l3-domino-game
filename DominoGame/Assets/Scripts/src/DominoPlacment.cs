using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DominoCommon.com.domino.common.Scripts.Models;
using DominoCommon.com.domino.common.Scripts.Enums;
using DominoCommon.com.domino.common.Scripts.Exceptions;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;
using System.Threading;
public class DominoPlacment : MonoBehaviour
{

    public static Domino dominoPress;
    public static Vector3 positionLeft;
    public static Vector3 positionRight;

    // Start is called before the first frame update
    void Start()
    {
        
    }
    public void PlaceLeft() {
        GameSetUp.game.DominoPlayed(dominoPress,PlacementSide.Left);
        GameSetUp.RefreshDomino(dominoPress);
        GameSetUp.Turn(positionLeft,new Vector3(0,0,90), dominoPress.ComponentName);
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
        positionLeft += new Vector3(-154,0,0);

    }

    public void PlaceRight() {
        GameSetUp.game.DominoPlayed(dominoPress, PlacementSide.Right);
        GameSetUp.RefreshDomino(dominoPress);
        GameSetUp.Turn(positionRight,new Vector3(0,0,90), dominoPress.ComponentName);
        if(GameSetUp.game.FindWinner()!=-1) {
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
    // Update is called once per frame
    void Update()
    {
        
    }
}
