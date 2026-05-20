using System.Collections.Generic;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    // ============ VARIABLES ============

    [Header("Configuration")]
    [Tooltip("ScriptableObject containing all point values and multiplier settings.")]
    [SerializeField] private ScoreConfig scoreConfig;

    private HighScoreManager highScoreManager;
    private ScoreCalculator calculator;
    private int currentScore;

    private ScoreUI scoreUI;
    private HighScoreUI highScoreUI;

    // ============ PUBLIC PROPERTIES ============

    public int CurrentScore => currentScore;

    // ============ UNITY EVENTS ============

    void Awake()
    {
        if (scoreConfig == null)
        {
            Debug.LogError("ScoreManager: ScoreConfig is missing! Please assign it in the Inspector.", this);
            return;
        }
        scoreUI = Object.FindFirstObjectByType<ScoreUI>();
        highScoreUI = Object.FindFirstObjectByType<HighScoreUI>();

        highScoreManager = Object.FindFirstObjectByType<HighScoreManager>();

        calculator = new ScoreCalculator();
        currentScore = 0;
    }

    // ============ PUBLIC API ============

    public void ReportPlacement(int placedBlockCount)
    {
        if (scoreConfig == null) return;

        int gained = calculator.CalculatePlacementScore(scoreConfig, placedBlockCount);
        AddScore(gained);

        Debug.Log($"[ScoreManager] Placement: +{gained} ({placedBlockCount} blocks). Total: {currentScore}");
    }

    public void ReportBonusMatch(int bonusCount)
    {
        if (scoreConfig == null) return;

        int gained = calculator.CalculateBonusMatchScore(scoreConfig, bonusCount);
        AddScore(gained);

        Debug.Log($"[ScoreManager] Bonus color match: +{gained} ({bonusCount} squares x{scoreConfig.bonusColorMultiplier}). Total: {currentScore}");
    }
    public void ReportClear(List<int> clearedRows, List<int> clearedColumns, List<int> clearedBoxes)
    {
        if (scoreConfig == null) return;

        int gained = calculator.CalculateClearBonus(scoreConfig, clearedRows, clearedColumns, clearedBoxes);
        AddScore(gained);

        Debug.Log($"[ScoreManager] Clear bonus: +{gained} " +
                  $"(rows:{clearedRows.Count} cols:{clearedColumns.Count} boxes:{clearedBoxes.Count}). " +
                  $"Total: {currentScore}");
    }

    public void ResetScore()
    {
        currentScore = 0;
        Debug.Log("[ScoreManager] Score has been reset.");
    }

    // ============ LOGIC ============

    private void AddScore(int amount)
    {
        currentScore += amount;
        highScoreUI?.UpdateSlider(currentScore, highScoreManager.HighScore);
        scoreUI?.OnScoreGained(amount);
    }
}