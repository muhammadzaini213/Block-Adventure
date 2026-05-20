using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BonusPopupUI : MonoBehaviour
{
    [Header("UI Components")]
    [SerializeField] private Image bonusTypeImage;
    [SerializeField] private Image bonusImage;
    [SerializeField] private Image plusImage;

    [Header("Bonus Sprites")]
    [SerializeField] private Sprite blueBonusSprite;
    [SerializeField] private Sprite greenBonusSprite;
    [SerializeField] private Sprite mintBonusSprite;
    [SerializeField] private Sprite orangeBonusSprite;
    [SerializeField] private Sprite yellowBonusSprite;
    [SerializeField] private Sprite pinkBonusSprite;
    [SerializeField] private Sprite purpleBonusSprite;

    [Header("Popup Animation")]
    [SerializeField] private float punchScale = 1.3f;
    [SerializeField] private float animDuration = 0.4f;
    [SerializeField] private float swayAmount = 8f;
    [SerializeField] private float swayDuration = 0.8f;
    [SerializeField] private float displayDuration = 2f;
    [SerializeField] private float dismissDuration = 0.3f;

    [Header("Audio")]
    [SerializeField] private AudioClip bonusPopupSound;
    [SerializeField] [Range(0f, 10f)] private float bonusPopupVolume = 2f;

    private void OnEnable()
    {
        transform.localScale = Vector3.zero;

        SfxPlayer.Instance.PlayUISfx(bonusPopupSound, bonusPopupVolume);
        
        StartCoroutine(PopupAnimation());
    }

    private IEnumerator PopupAnimation()
    {
        float t = 0f;
        while (t < animDuration)
        {
            t += Time.deltaTime;
            float progress = t / animDuration;
            float scale;
            if (progress < 0.5f) scale = Mathf.Lerp(0f, punchScale, progress * 2f);
            else scale = Mathf.Lerp(punchScale, 1f, (progress - 0.5f) * 2f);
            transform.localScale = Vector3.one * scale;
            yield return null;
        }
        transform.localScale = Vector3.one;

        t = 0f;
        while (t < swayDuration)
        {
            t += Time.deltaTime;
            float progress = t / swayDuration;
            float angle = Mathf.Sin(progress * Mathf.PI * 3f) * swayAmount * (1f - progress);
            transform.localRotation = Quaternion.Euler(0f, 0f, angle);
            yield return null;
        }
        transform.localRotation = Quaternion.identity;

        yield return new WaitForSeconds(displayDuration);

        t = 0f;
        while (t < dismissDuration)
        {
            t += Time.deltaTime;
            float progress = t / dismissDuration;
            float scale = Mathf.Lerp(1f, 0f, progress);
            transform.localScale = Vector3.one * scale;
            yield return null;
        }

        transform.localScale = Vector3.zero;
        gameObject.SetActive(false);
    }

    public void SetBonusSprite(ColorOption colorOption)
    {
        if (bonusTypeImage == null) return;

        switch (colorOption)
        {
            case ColorOption.Blue:
                bonusTypeImage.sprite = blueBonusSprite;
                break;
            case ColorOption.Green:
                bonusTypeImage.sprite = greenBonusSprite;
                break;
            case ColorOption.Mint:
                bonusTypeImage.sprite = mintBonusSprite;
                break;
            case ColorOption.Orange:
                bonusTypeImage.sprite = orangeBonusSprite;
                break;
            case ColorOption.Yellow:
                bonusTypeImage.sprite = yellowBonusSprite;
                break;
            case ColorOption.Pink:
                bonusTypeImage.sprite = pinkBonusSprite;
                break;
            case ColorOption.Purple:
                bonusTypeImage.sprite = purpleBonusSprite;
                break;
            default:
                Debug.LogWarning("BonusPopupUI: Unhandled ColorOption value!", this);
                break;
        }
    }
}