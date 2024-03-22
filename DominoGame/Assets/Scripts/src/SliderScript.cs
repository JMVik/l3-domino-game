using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SliderScript : MonoBehaviour
{
    public Slider slider;
    public TMP_Text percentageText;

    void Update()
    {
        float percentageFilled = slider.value / slider.maxValue * 100f;
        percentageText.text = percentageFilled.ToString("F0") + "%";
    }
}
