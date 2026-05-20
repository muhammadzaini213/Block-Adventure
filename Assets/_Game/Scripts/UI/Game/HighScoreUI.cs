using UnityEngine;

public class HighScoreUI : MonoBehaviour
{
    // ============ VARIABLES ============
    [SerializeField] private TMPro.TextMeshProUGUI highScoreText;

    // ============ PUBLIC API ============

    public void UpdateHighScoreDisplay(int highScore)
    {
        if (highScoreText != null)
        {
            highScoreText.text = $"{highScore}";
        }
    }
}