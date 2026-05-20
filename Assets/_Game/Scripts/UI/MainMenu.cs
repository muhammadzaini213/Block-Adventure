using UnityEngine;

public class MainMenu : MonoBehaviour
{
    // ============ VARIABLES ============

    [Header("Scene Management")]
    [Tooltip("The name of the main gameplay scene to load when starting the game.")]
    [SerializeField] private string gameplaySceneName = "MainGameplay";

    // ============ UNITY EVENTS ============

    void Start()
    {
        // Optional: Add any main menu initialization logic here
    }

    // ============ UI INTERACTIONS ============

    public void OnStartGameButtonPressed()
    {
        if (!string.IsNullOrEmpty(gameplaySceneName))
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(gameplaySceneName);
        }
        else
        {
            Debug.LogError("Gameplay scene name is not set in the MainMenu script!");
        }
    }

    public void OnExitGameButtonPressed()
    {
        Application.Quit();
    }
}