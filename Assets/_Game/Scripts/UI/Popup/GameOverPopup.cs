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

    [Header("Audio")]
    [SerializeField]
    private AudioClip gameOverSound;
    [SerializeField]
    [Range(0f, 10f)]
    private float gameOverSoundVolume = 0.8f;

    [SerializeField] private AudioClip newHighScoreSound;

    [SerializeField]
    [Range(0f, 10f)]
    private float newHighScoreSoundVolume = 0.8f;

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

        if (isNewHighScore && newHighScoreSound != null)
        {
            SfxPlayer.Instance?.PlayUISfx(newHighScoreSound, newHighScoreSoundVolume);
        }
        else if (!isNewHighScore && gameOverSound != null)
        {
            SfxPlayer.Instance?.PlayUISfx(gameOverSound, gameOverSoundVolume);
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