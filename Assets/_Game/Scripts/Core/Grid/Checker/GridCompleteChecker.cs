using System.Collections.Generic;
using UnityEngine;

public class GridCompleteChecker : MonoBehaviour
{
    // ============ VARIABLES ============

    private Grid grid;
    private GridLineDetector lineDetector;
    private GridIndexCollector indexCollector;
    private GridClearBlink clearBlinkHandler;
    private ScoreManager scoreManager;


    [Header("Audio")]
    [SerializeField] private AudioClip clearSound;
    [SerializeField][Range(0f, 10f)] private float clearVolume = 2f;

    // ============ UNITY EVENTS ============

    void Awake()
    {
        grid = GetComponent<Grid>();
        if (grid == null)
        {
            Debug.LogWarning("GridCompleteChecker: Grid component not found on the same GameObject.");
        }

        lineDetector = new GridLineDetector();
        indexCollector = new GridIndexCollector();
        clearBlinkHandler = new GridClearBlink();
        scoreManager = Object.FindFirstObjectByType<ScoreManager>();

        if (scoreManager == null)
        {
            Debug.LogWarning("GridCompleteChecker: ScoreManager not found in scene. Clear bonuses will not be tracked.");
        }
    }

    void Start()
    {
        if (grid == null)
        {
            Debug.LogError("GridCompleteChecker: Grid reference is missing!", this);
        }
    }

    // ============ PUBLIC API ============

    public void RunLineCheck(System.Action onClearCompleted = null)
    {
        if (grid == null) return;

        List<int> completedRows = lineDetector.GetCompletedRows(grid);
        List<int> completedColumns = lineDetector.GetCompletedColumns(grid);
        List<int> completedBoxes = lineDetector.GetCompletedBoxes(grid);

        if (completedRows.Count == 0 && completedColumns.Count == 0 && completedBoxes.Count == 0)
        {
            onClearCompleted?.Invoke();
            return;
        }

        BonusManager.Instance?.CycleBonusColor();

        HashSet<int> squareIndicesToClear = indexCollector.Collect(grid, completedRows, completedColumns, completedBoxes);
        HashSet<int> bonusSquares = lineDetector.GetBonusColorSquares(grid, BonusManager.Instance.currentColorIndex);
        int bonusCount = 0;

        foreach (int index in bonusSquares)
        {
            if (squareIndicesToClear.Add(index))
            {
                bonusCount++;
            }
        }

        scoreManager?.ReportClear(completedRows, completedColumns, completedBoxes);

        if (bonusCount > 0)
        {
            scoreManager?.ReportBonusMatch(bonusCount);
            Debug.Log($"[GridCompleteChecker] Bonus clear! {bonusCount} squares matched NEW bonus color.");
        }
        SfxPlayer.Instance.PlayUISfx(clearSound, clearVolume);

        StartCoroutine(clearBlinkHandler.ClearSquaresWithDelay(squareIndicesToClear, grid, onClearCompleted));
    }
}