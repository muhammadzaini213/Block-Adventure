using UnityEngine;

public class HighScoreManager : MonoBehaviour
{
    // ============ VARIABLES ============

    private int highScore;
    private HighScoreUI highScoreUI;

    // ============ PUBLIC PROPERTIES ============

    public int HighScore => highScore;

    // ============ UNITY EVENTS ============

    void Awake()
    {
        highScoreUI = Object.FindFirstObjectByType<HighScoreUI>();
        LoadHighScore();
    }

    // ============ PUBLIC API ============

    public bool TryUpdateHighScore(int newScore)
    {
        if (newScore <= highScore) return false;

        highScore = newScore;
        SaveHighScore();
        Debug.Log($"[HighScoreManager] New high score: {highScore}");
        return true;
    }

    public void ResetHighScore()
    {
        highScore = 0;
        SaveHighScore();
        Debug.Log("[HighScoreManager] High score reset to 0.");
    }

    // ============ PRIVATE METHODS ============

    private void LoadHighScore()
    {
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        highScoreUI?.UpdateHighScoreDisplay(highScore);
        Debug.Log($"[HighScoreManager] Loaded high score: {highScore}");
    }

    private void SaveHighScore()
    {
        PlayerPrefs.SetInt("HighScore", highScore);
        PlayerPrefs.Save();
        Debug.Log($"[HighScoreManager] Saved high score: {highScore}");
    }
}