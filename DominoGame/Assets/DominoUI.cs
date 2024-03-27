using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DominoCommon.com.domino.common.Scripts.Models;
using DominoCommon.com.domino.common.Scripts.Enums;
using DominoCommon.com.domino.common.Scripts.Exceptions;

public class DominoUI : MonoBehaviour
{
    public Domino DominoV;
    // Start is called before the first frame update
    void Start()
    {
    }

    public void Onclick(){
        Debug.Log(DominoV.ToString());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
