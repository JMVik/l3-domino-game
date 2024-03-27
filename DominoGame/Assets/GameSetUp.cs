using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DominoCommon.com.domino.common.Scripts.Models;
using DominoCommon.com.domino.common.Scripts.Enums;
using DominoCommon.com.domino.common.Scripts.Exceptions;


public class GameSetUp : MonoBehaviour
{
    public static Game game;
    // Start is called before the first frame update
    void Start()
    {
        game = new Game(GameMode.UnRanked); //TODO changer le parametre
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
