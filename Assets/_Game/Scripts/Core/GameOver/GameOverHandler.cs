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
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        
        highScoreManager.TryUpdateHighScore(scoreManager.CurrentScore);

        Debug.Log("[GameOverHandler] Game over screen displayed.");
    }

    public void RestartGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
        );
    }
}