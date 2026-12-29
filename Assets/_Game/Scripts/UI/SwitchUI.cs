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

    private void Start()
    {
        // Show the saved setting, so the switch matches what the player hears.
        float volume = switchType == SwitchType.SFX
            ? SfxPlayer.Instance.GetSfxVolume()
            : MusicPlayer.Instance.GetMusicVolume();

        isOn = volume > 0f;
        UpdateSwitchPosition();
    }

    public void Toggle()
    {
        isOn = !isOn;

        UpdateSwitchPosition();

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

    private void UpdateSwitchPosition()
    {
        if (switchImage != null)
            switchImage.rectTransform.anchoredPosition = isOn ? onPos.anchoredPosition : offPos.anchoredPosition;
    }
}