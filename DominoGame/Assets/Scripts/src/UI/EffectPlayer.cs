using UnityEngine;

public class EffectPlayer : MonoBehaviour
{
    private static EffectPlayer instance = null;
    public static EffectPlayer Instance
    {
        get { return instance; }
    }
    public AudioSource audioSource;
    public const int MaxSliderValue = 100;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        else
        {
            instance = this;
        }
        DontDestroyOnLoad(this.gameObject);

        LoadVolumeSettings();
    }

    private void LoadVolumeSettings()
    {
        // Load volume preferences from the client
        float effectVolume = PlayerPrefs.GetFloat("SoundEffectsVolume", MaxSliderValue);

        audioSource.volume = effectVolume;
        Debug.Log("Effect Volume set to: " + audioSource.volume);
    }
}
