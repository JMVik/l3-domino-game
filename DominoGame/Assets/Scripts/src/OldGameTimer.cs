using TMPro;
using UnityEngine;

public class OldGameTimer : MonoBehaviour
{
    private float TimeLeft = 600f;
    private bool TimerOn = false;

    public TMP_Text TimerText;

    void Start()
    {
        TimerOn = true;
    }

    void UpdateTimer(float currentTime)
    {
        currentTime += 1;

        float minutes = Mathf.FloorToInt(currentTime / 60);
        float seconds = Mathf.FloorToInt(currentTime % 60);

        TimerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    void Update()
    {
        if (TimerOn)
        {
            if (TimeLeft > 0f)
            {
                TimeLeft -= Time.deltaTime;
                UpdateTimer(TimeLeft);
            }
            else
            {
                Debug.Log("Fin de partie");
                TimeLeft = 0f;
                TimerOn = false;
            }
        }
    }
}
