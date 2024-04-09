using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Text.RegularExpressions;
using DominoCommon.com.domino.common;
using System.Net;
using System.Net.Sockets;
using System.IO;

public class Parametres : MonoBehaviour
{
    public TMP_Dropdown Resolution;
    public TMP_Dropdown Window;
    public int ResolutionLastAplliedValue = 0;
    public int FenetreLastAplliedValue = 0;
    private int ResolutionPreviousAppliedValue = 0;
    private int FenetrePreviousAppliedValue = 0;
    private float ScrollSpeed = 50.0f;
    private Resolution NativeResolution;

    public void Start()
    {
        // Valeur de la vitesse de défilement
        Resolution.transform.Find("Template").GetComponent<ScrollRect>().scrollSensitivity = ScrollSpeed;

        // Initier la résolution à la résolution native de l'écran puis l'ajouter au réglages
        NativeResolution = Screen.currentResolution;
        Screen.SetResolution(NativeResolution.width, NativeResolution.height, true);
        Resolution.options.Insert(0, new TMP_Dropdown.OptionData("Native : " + NativeResolution.width + "x" + NativeResolution.height));
    }

    public void AppliquerParametres()
    {
        switch (Resolution.value)
        {
            case 0:
                Screen.SetResolution(NativeResolution.width, NativeResolution.height, true);
                break;
            case 1:
                Screen.SetResolution(1920, 1080, true);
                break;
            case 2:
                Screen.SetResolution(1600, 900, true);
                break;
            case 3:
                Screen.SetResolution(1366, 768, true);
                break;
            case 4:
                Screen.SetResolution(1280, 800, true);
                break;
            case 5:
                Screen.SetResolution(1024, 720, true);
                break;
            case 6:
                Screen.SetResolution(1024, 768, true);
                break;
        }
        switch (Window.value)
        {
            case 0:
                Screen.fullScreen = true;
                break;
            case 1:
            case 2:
                Screen.fullScreen = false;
                break;
        }
        if ((ResolutionPreviousAppliedValue != ResolutionLastAplliedValue) && (ResolutionLastAplliedValue != Resolution.value))
        {
            ResolutionPreviousAppliedValue = ResolutionLastAplliedValue;
        }
        if ((FenetrePreviousAppliedValue != FenetreLastAplliedValue) && (FenetreLastAplliedValue != Window.value))
        {
            FenetrePreviousAppliedValue = FenetreLastAplliedValue;
        }
        ResolutionLastAplliedValue = Resolution.value;
        FenetreLastAplliedValue = Window.value;
    }

    public void DefaultParametres()
    {
        Resolution.value = 0;
        Window.value = 0;
    }

    public void UndoParametres()
    {
        Resolution.value = ResolutionPreviousAppliedValue;
        Window.value = FenetrePreviousAppliedValue;
    }
}
