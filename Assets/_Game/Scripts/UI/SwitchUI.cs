using UnityEngine;
using UnityEngine.UI;

public enum SwitchType { SFX, Music }

public class SwitchUI : MonoBehaviour
{
    [SerializeField] private RectTransform offPos;
    [SerializeField] private RectTransform onPos;
    [SerializeField] private Image switchImage;
    [SerializeField] private SwitchType switchType;

    [Header("Audio")]
    [SerializeField] private AudioClip switchSound;
    [SerializeField] [Range(0f, 10f)] private float switchVolume = 2f;

    private bool isOn = true;

    public void Toggle()
    {
        isOn = !isOn;

        if (switchImage != null)
            switchImage.rectTransform.anchoredPosition = isOn ? onPos.anchoredPosition : offPos.anchoredPosition;

        SfxPlayer.Instance.PlayUISfx(switchSound, switchVolume);

        switch (switchType)
        {
            case SwitchType.SFX:
                SfxPlayer.Instance.SetSfxVolume(isOn ? 1f : 0f);
                break;
            case SwitchType.Music:
                MusicPlayer.Instance.SetMusicVolume(isOn ? 1f : 0f);
                break;
        }
    }
}