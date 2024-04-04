using DominoCommon.com.domino.common.Scripts.Models;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DominoPlacment : MonoBehaviour
{

    public static Domino dominoPress;

    // Start is called before the first frame update
    void Start()
    {
        
    }
    public void PlaceLeft() {
        Debug.Log(dominoPress);
    }

    public void PlaceRight() { 
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
