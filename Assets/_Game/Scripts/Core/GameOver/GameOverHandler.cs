using UnityEngine;

public class GameOverHandler : MonoBehaviour
{
    // ============ VARIABLES ============

    [Header("UI References")]
    [Tooltip("The root GameObject of the game over screen panel to activate when the game ends.")]
    [SerializeField] private GameObject gameOverPanel;
    private ScoreManager scoreManager;
    private HighScoreManager highScoreManager;

    // ============ UNITY EVENTS ============
    void Awake()
    {
        scoreManager = Object.FindFirstObjectByType<ScoreManager>();
        highScoreManager = Object.FindFirstObjectByType<HighScoreManager>();
    }

    // ============ PUBLIC API ============

    public void TriggerGameOver()
    {
        bool isNewHighScore = highScoreManager.TryUpdateHighScore(scoreManager.CurrentScore);

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            gameOverPanel.GetComponentInChildren<GameOverPopup>(true)?.SetHighScoreStatus(isNewHighScore);
        }

        Debug.Log("[GameOverHandler] Game over screen displayed.");
    }

    public void RestartGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
        );
    }
}