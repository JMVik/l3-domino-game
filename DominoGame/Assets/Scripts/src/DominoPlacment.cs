using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DominoCommon.com.domino.common.Scripts.Models;
using DominoCommon.com.domino.common.Scripts.Enums;
using DominoCommon.com.domino.common.Scripts.Exceptions;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;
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
        positionLeft += new Vector3(-154,0,0);

    }

    public void PlaceRight() {
        GameSetUp.game.DominoPlayed(dominoPress, PlacementSide.Right);
        GameSetUp.RefreshDomino(dominoPress);
        GameSetUp.Turn(positionRight,new Vector3(0,0,90), dominoPress.ComponentName);
        positionRight += new Vector3(154, 0, 0);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
