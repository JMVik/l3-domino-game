using UnityEngine;

public class EffectPlayer : MonoBehaviour
{
    private static EffectPlayer instance = null;
    public static EffectPlayer Instance
    {
        get { return instance; }
    }
    [SerializeField] private AudioSource audioSource;
    private AudioClip hoverClip;
    private AudioClip clickClip;
    private const int MaxSliderValue = 100;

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

        hoverClip = Resources.Load<AudioClip>("Audios/hover_effect");
        clickClip = Resources.Load<AudioClip>("Audios/click_effect");

        LoadVolumeSettings();
    }

    private void LoadVolumeSettings()
    {
        // Load volume preferences from the client
        float effectVolume = PlayerPrefs.GetFloat("SoundEffectsVolume", MaxSliderValue);

        audioSource.volume = effectVolume;
        Debug.Log("Effect Volume set to: " + audioSource.volume);
    }

    public void PlayHoverSoundEffect(float pitch)
    {
        audioSource.pitch = pitch;
        audioSource.PlayOneShot(hoverClip);
    }

    public void PlayClickSoundEffect(float pitch)
    {
        audioSource.pitch = pitch;
        audioSource.PlayOneShot(clickClip);
    }
}
