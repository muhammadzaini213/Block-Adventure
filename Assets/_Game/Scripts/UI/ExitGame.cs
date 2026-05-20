using UnityEngine;

public class ExitGame : MonoBehaviour
{
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    // ============ UI INTERACTIONS ============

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