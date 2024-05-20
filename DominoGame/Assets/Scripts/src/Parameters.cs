using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization.Settings;
using System.Collections.Generic;
using System.Linq;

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

    private Resolution[] SupportedResolutions;
    private const int MaxSliderValue = 100;
    private readonly float ScrollSpeed = 50.0f;

    public void Start()
    {
        SupportedResolutions = Screen.resolutions;
        // Remove the double resolutions
        SupportedResolutions = SupportedResolutions.Distinct(new ResolutionComparer()).ToArray();
        // Keep only the resolutions that are 16:9
        SupportedResolutions = SupportedResolutions.Where(res => res.width / 16 == res.height / 9).ToArray();
        // Reverse the resolutions
        SupportedResolutions = SupportedResolutions.Reverse().ToArray();

        // Pour avoir un défilement plus rapide
        Resolution.transform.Find("Template").GetComponent<ScrollRect>().scrollSensitivity = ScrollSpeed;
        Window.transform.Find("Template").GetComponent<ScrollRect>().scrollSensitivity = ScrollSpeed;
        Langue.transform.Find("Template").GetComponent<ScrollRect>().scrollSensitivity = ScrollSpeed;

        foreach (var res in SupportedResolutions)
            Resolution.options.Add(new TMP_Dropdown.OptionData(res.width + "x" + res.height));

        Resolution.RefreshShownValue();

        LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[0];
    }

    public void AppliquerParametres()
    {
        Screen.SetResolution(SupportedResolutions[Resolution.value].width, SupportedResolutions[Resolution.value].height, true);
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


    // Comparateur custom pour comparer les resolutions basé sur la largeur et la hauteur uniquement pour pouvoir retirer les doublons
    private class ResolutionComparer : IEqualityComparer<Resolution>
    {
        public bool Equals(Resolution x, Resolution y)
        {
            return x.width == y.width && x.height == y.height;
        }
        public int GetHashCode(Resolution obj)
        {
            return obj.width.GetHashCode() ^ obj.height.GetHashCode();
        }
    }

}
