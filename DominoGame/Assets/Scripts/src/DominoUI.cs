using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DominoCommon.com.domino.common.Scripts.Models;
using DominoCommon.com.domino.common.Scripts.Enums;
using DominoCommon.com.domino.common.Scripts.Exceptions;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;

public class DominoUI : MonoBehaviour
{
    public Domino DominoV;
    // Start is called before the first frame update
    void Start()
    {
    }

    public void Onclick(){
        List<int> listRight = new List<int>();
        List<int> listLeft = new List<int>();

        listRight = GameSetUp.game.RightSideValidPlacement(DominoV);
        listLeft = GameSetUp.game.LeftSideValidPlacement(DominoV);

        if(listRight.Count > 0)
        {
            GameObject.Find("Right").GetComponent<Button>().interactable = true;
        }
        else
        {
            GameObject.Find("Right").GetComponent<Button>().interactable = false;
        }
        if (listLeft.Count > 0)
        {
            GameObject.Find("Left").GetComponent<Button>().interactable = true;
        }
        else
        {
            GameObject.Find("Left").GetComponent<Button>().interactable = false;
        }

        //used in DominoPlacment 
        DominoPlacment.dominoPress = DominoV;
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
