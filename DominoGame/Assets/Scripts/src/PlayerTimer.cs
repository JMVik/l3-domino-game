using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerTimer : MonoBehaviour
{
    private const float TimerPerTurn = 60f;
    private bool TimerOn = false;

    public Image PlayerTimerIndicator;

    private Coroutine autoClose;

    public void StartTimer()
    {
        TimerOn = true;
        autoClose = StartCoroutine(AutoClosePopup(TimerPerTurn));
        PlayerTimerIndicator.fillAmount = 1f;
    }

    /*void UpdateTimer(float currentTime)
    {
        currentTime += 1;

        float minutes = Mathf.FloorToInt(currentTime / 60);
        float seconds = Mathf.FloorToInt(currentTime % 60);

        *//*if (timerPlayers[GameSetUp.game.CurrentPlayer] >= 0)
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
        }*//*
    }*/

    private IEnumerator AutoClosePopup(float delay)
    {
        yield return new WaitForSeconds(delay);
        ClosePopup();
    }

    private void ClosePopup()
    {
        PlayerTimerIndicator.enabled = false;
    }

    void Update()
    {
        if (TimerOn)
        {
            if (autoClose != null && PlayerTimerIndicator.enabled)
            {
                PlayerTimerIndicator.fillAmount -= (Time.deltaTime / TimerPerTurn);
            }
        }
    }
}
