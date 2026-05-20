using UnityEngine;

public class ExitGame : MonoBehaviour
{
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    [Header("Audio")]
    [SerializeField] private AudioClip menuButtonSound;
    [SerializeField][Range(0f, 10f)] private float menuButtonVolume = 2f;

    // ============ UI INTERACTIONS ============

    public void OnBackToMainMenuButtonPressed()
    {
        SfxPlayer.Instance.PlayUISfx(menuButtonSound, menuButtonVolume);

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