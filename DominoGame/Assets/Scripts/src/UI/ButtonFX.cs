using UnityEngine;
using UnityEngine.UI;

public class ButtonFX : MonoBehaviour
{
    public Button button;
    public AudioSource audioFx;
    public AudioClip hoverFx;
    public float hoverFxPitch;
    public AudioClip clickFx;
    public float clickFxPitch;

    public void HoverSound()
    {
        if (!button.interactable) return;
        audioFx.pitch = hoverFxPitch;
        audioFx.PlayOneShot(hoverFx);
    }

    public void ClickSound()
    {
        if (!button.interactable) return;
        audioFx.pitch = clickFxPitch;
        audioFx.PlayOneShot(clickFx);
    }
}
