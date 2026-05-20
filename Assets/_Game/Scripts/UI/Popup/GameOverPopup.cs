using UnityEngine;
using UnityEngine.UI;

public class GameOverPopup : MonoBehaviour
{
    // ============ VARIABLES ============
    [Header("Scene Management")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    [Header("UI References")]
    [SerializeField] private TMPro.TextMeshProUGUI finalScoreText;
    [SerializeField] private Image highScoreImage;

    [Header("Sprites")]
    [SerializeField] private Sprite newHighScoreSprite;
    [SerializeField] private Sprite gameOverSprite;

    private ScoreManager scoreManager;

    void Awake()
    {
        scoreManager = Object.FindFirstObjectByType<ScoreManager>();

    }

    void OnEnable()
    {
        if (finalScoreText != null && scoreManager != null)
        {
            finalScoreText.text = $"{scoreManager.CurrentScore}";
        }
    }

    public void SetHighScoreStatus(bool isNewHighScore)
    {
        if (highScoreImage != null)
        {
            highScoreImage.sprite = isNewHighScore ? newHighScoreSprite : gameOverSprite;
        }
    }

    public void RetryGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
        );
    }

    public void OnBackToMainMenuButtonPressed()
    {
        if (!string.IsNullOrEmpty(mainMenuSceneName))
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(mainMenuSceneName);
        }
        else
        {
            Debug.LogError("Gameplay scene name is not set in the MainMenu script!");
        }
    }

}