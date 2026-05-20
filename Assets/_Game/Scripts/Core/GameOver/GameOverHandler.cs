using UnityEngine;

public class GameOverHandler : MonoBehaviour
{
    // ============ VARIABLES ============

    [Header("UI References")]
    [Tooltip("The root GameObject of the game over screen panel to activate when the game ends.")]
    [SerializeField] private GameObject gameOverPanel;

    // ============ PUBLIC API ============

    public void TriggerGameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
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