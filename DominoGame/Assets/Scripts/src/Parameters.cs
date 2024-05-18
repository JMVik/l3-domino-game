using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization.Settings;

public class Parameters : MonoBehaviour
{
    public TMP_Dropdown Resolution;
    public TMP_Dropdown Window;
    public TMP_Dropdown Langue;
    public GameObject SliderSons;
    public GameObject SliderMusiques;

    public int ResolutionLastAplliedValue = 0;
    public int FenetreLastAplliedValue = 0;
    public int LangueLastAplliedValue = 0;

    private int ResolutionPreviousAppliedValue = 0;
    private int FenetrePreviousAppliedValue = 0;
    private int LanguePreviousAppliedValue = 0;

    private Resolution NativeResolution;
    private const int MaxSliderValue = 100;
    private readonly float ScrollSpeed = 50.0f;

    public void Start()
    {
        // Valeur de la vitesse de défilement
        Resolution.transform.Find("Template").GetComponent<ScrollRect>().scrollSensitivity = ScrollSpeed;

        // Initier la résolution à la résolution native de l'écran puis l'ajouter au réglages
        NativeResolution = Screen.currentResolution;
        Screen.SetResolution(NativeResolution.width, NativeResolution.height, true);
        Resolution.options.Insert(0, new TMP_Dropdown.OptionData("Native : " + NativeResolution.width + "x" + NativeResolution.height));

        AppliquerParametres();
    }

    public void AppliquerParametres()
    {
        switch (Resolution.value)
        {
            case 0:
                Screen.SetResolution(NativeResolution.width, NativeResolution.height, true);
                break;
            case 1:
                Screen.SetResolution(3840, 2160, true);
                break;
            case 2:
                Screen.SetResolution(2560, 1440, true);
                break;
            case 3:
                Screen.SetResolution(1920, 1080, true);
                break;
            case 4:
                Screen.SetResolution(1600, 900, true);
                break;
            case 5:
                Screen.SetResolution(1366, 768, true);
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
        switch (Langue.value)
        {
            case 0:
                LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[0];
                break;
            case 1:
                LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[1];
                break;
            case 2:
                LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[2];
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
        if ((LanguePreviousAppliedValue != LangueLastAplliedValue) && (LangueLastAplliedValue != Langue.value))
        {
            LanguePreviousAppliedValue = LangueLastAplliedValue;
        }

        ResolutionLastAplliedValue = Resolution.value;
        FenetreLastAplliedValue = Window.value;
        LangueLastAplliedValue = Langue.value;
    }

    public void DefaultParametres()
    {
        Resolution.value = 0;
        Window.value = 0;
        Langue.value = 0;
        SliderSons.GetComponent<Slider>().value = MaxSliderValue;
        SliderMusiques.GetComponent<Slider>().value = 100;
    }

    public void UndoParametres()
    {
        Resolution.value = ResolutionPreviousAppliedValue;
        Window.value = FenetrePreviousAppliedValue;
        Langue.value = LanguePreviousAppliedValue;
    }
}
