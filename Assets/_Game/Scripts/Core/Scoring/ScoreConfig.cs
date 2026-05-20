using UnityEngine;

[CreateAssetMenu(fileName = "ScoreConfig", menuName = "Game/Score Config")]
public class ScoreConfig : ScriptableObject
{
    // ============ VARIABLES ============

    [Header("Placement Points")]
    [Tooltip("Points awarded per individual block cell successfully placed onto the grid.")]
    public int pointsPerBlock = 1;

    [Header("Clear Bonus Points")]
    [Tooltip("Flat bonus points awarded for each completed row that gets cleared.")]
    public int bonusPerRow = 10;

    [Tooltip("Flat bonus points awarded for each completed column that gets cleared.")]
    public int bonusPerColumn = 10;

    [Tooltip("Flat bonus points awarded for each completed 3x3 box that gets cleared.")]
    public int bonusPerBox = 30;

    [Header("Combo Multiplier")]
    [Tooltip("Each additional line cleared simultaneously beyond the first adds this multiplier to the total clear bonus.")]
    public float comboMultiplierStep = 0.5f;

    [Header("Bonus Color Match")]
    [Tooltip("Multiplier applied to blocks that match the active bonus color when cleared.")]
    public float bonusColorMultiplier = 2f;
}