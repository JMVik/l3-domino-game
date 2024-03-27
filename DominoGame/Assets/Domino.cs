using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Domino : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void OnClick()
    {
        GameSetUp.game.Gameboard.AddDominoToGameBoard();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
