using UnityEngine;
using UnityEngine.UI;

public class HighScoreUI : MonoBehaviour
{
    // ============ VARIABLES ============
    [SerializeField] private TMPro.TextMeshProUGUI highScoreText;
    [SerializeField] private Slider slider;

    // ============ UNITY EVENTS ============
    void Start()
    {
        UpdateSlider(0, 100);
    }

    // ============ PUBLIC API ============

    public void UpdateHighScoreDisplay(int highScore)
    {
        if (highScoreText != null)
        {
            highScoreText.text = $"{highScore}";
        }
    }

    public void UpdateSlider(int value, int maxValue)
    {
        slider.maxValue = Mathf.Max(1, maxValue);
        slider.value = value;
    }
}