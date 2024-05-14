using System.Collections;

using UnityEngine;
using UnityEngine.UI;

public class PlayerTimer : MonoBehaviour
{
    [SerializeField] private float timerPerTurn = 60f;

    public Image PlayerTimerIndicator;

    private Coroutine autoClose;

    public void StartTimer()
    {
        PlayerTimerIndicator.enabled = true;
        autoClose = StartCoroutine(AutoClosePopup(timerPerTurn));
        PlayerTimerIndicator.fillAmount = 1f;
    }

    private IEnumerator AutoClosePopup(float delay)
    {
        yield return new WaitForSeconds(delay);
        StopTimer();
    }

    public void StopTimer()
    {
        StopAllCoroutines();
        PlayerTimerIndicator.enabled = false;
    }

    private void Update()
    {
        if (autoClose != null && PlayerTimerIndicator.enabled)
        {
            PlayerTimerIndicator.fillAmount -= Time.deltaTime / timerPerTurn;
        }
    }
}
