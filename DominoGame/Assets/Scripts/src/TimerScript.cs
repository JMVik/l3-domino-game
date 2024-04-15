using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class TimerScript : MonoBehaviour
{
    public List<float> timerPlayers;

    private TextMeshProUGUI textTimer;
    private float timer = 0f;
    private float interval = 1f;
    // Start is called before the first frame update
    void Start()
    {
        timerPlayers = new List<float>();
        for (int i = 0; i < 4; i++)
        {
            timerPlayers.Add(59f);
        }
        textTimer =GameObject.Find("Timer").GetComponent<TextMeshProUGUI>();
    }
    public void UpdateValueEverySecond()
    {
        if (timerPlayers[GameSetUp.game.CurrentPlayer]>=0)
        {
            if (timerPlayers[GameSetUp.game.CurrentPlayer] < 10)
            {
                textTimer.color = Color.red;
                textTimer.text = "00:0" + timerPlayers[GameSetUp.game.CurrentPlayer];
            }
            else
            {
                textTimer.text = "00:" + timerPlayers[GameSetUp.game.CurrentPlayer];
            }
            timerPlayers[GameSetUp.game.CurrentPlayer] -= 1f;
        }

    }
// Update is called once per frame
    void Update()
        {
        timer += Time.deltaTime;
        if (timer >= interval)
        {
            
            UpdateValueEverySecond();
            timer = 0f;
        }


    }
}
