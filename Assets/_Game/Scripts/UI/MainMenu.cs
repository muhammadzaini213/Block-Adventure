using UnityEngine;

public class MainMenu : MonoBehaviour
{
    // ============ VARIABLES ============

    [Header("Scene Management")]
    [Tooltip("The name of the main gameplay scene to load when starting the game.")]
    [SerializeField] private string gameplaySceneName = "MainGameplay";

    [Header("Audio")]
    [SerializeField] private AudioClip menuButtonSound;
    [SerializeField] [Range(0f, 10f)] private float menuButtonVolume = 2f;

    // ============ UI INTERACTIONS ============

    public void OnStartGameButtonPressed()
    {
        SfxPlayer.Instance.PlayUISfx(menuButtonSound, menuButtonVolume);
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
        SfxPlayer.Instance.PlayUISfx(menuButtonSound, menuButtonVolume);
        Application.Quit();
    }
}