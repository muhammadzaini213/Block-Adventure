using System.Collections.Generic;
using UnityEngine;

public class ScoreCalculator
{
    // ============ LOGIC ============

    public int CalculatePlacementScore(ScoreConfig config, int placedBlockCount)
    {
        return config.pointsPerBlock * placedBlockCount;
    }

    public int CalculateBonusMatchScore(ScoreConfig config, int bonusCount)
    {
        int baseScore = bonusCount * config.pointsPerBlock;
        return Mathf.RoundToInt(baseScore * config.bonusColorMultiplier);
    }

    public int CalculateClearBonus(ScoreConfig config, List<int> clearedRows, List<int> clearedColumns, List<int> clearedBoxes)
    {
        int flatBonus = 0;
        flatBonus += clearedRows.Count * config.bonusPerRow;
        flatBonus += clearedColumns.Count * config.bonusPerColumn;
        flatBonus += clearedBoxes.Count * config.bonusPerBox;

        int totalCleared = clearedRows.Count + clearedColumns.Count + clearedBoxes.Count;
        float comboMultiplier = 1f + (totalCleared - 1) * config.comboMultiplierStep;

        return (int)(flatBonus * comboMultiplier);
    }
}