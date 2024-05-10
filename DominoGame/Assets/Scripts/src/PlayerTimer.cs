using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerTimer : MonoBehaviour
{
    private float TimerPerTurn = 60f;

    public Image PlayerTimerIndicator;

    private Coroutine autoClose;

    public void StartTimer()
    {
        autoClose = StartCoroutine(AutoClosePopup(TimerPerTurn));
        PlayerTimerIndicator.fillAmount = 1f;
    }

    private IEnumerator AutoClosePopup(float delay)
    {
        yield return new WaitForSeconds(delay);
        StopTimer();
    }

    private void StopTimer()
    {
        PlayerTimerIndicator.enabled = false;
        TimerPerTurn = 60f;
    }

    void Update()
    {
        if (autoClose != null && PlayerTimerIndicator.enabled)
        {
            PlayerTimerIndicator.fillAmount -= (Time.deltaTime / TimerPerTurn);
        }
    }
}
