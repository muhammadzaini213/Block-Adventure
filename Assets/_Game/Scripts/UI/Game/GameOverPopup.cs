using UnityEngine;

public class GameOverPopup : MonoBehaviour
{
    // ============ VARIABLES ============
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    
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