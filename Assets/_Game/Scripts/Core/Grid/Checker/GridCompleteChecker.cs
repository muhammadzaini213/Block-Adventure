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

    // Squares that are scored but still playing the clear animation.
    private readonly HashSet<int> pendingSquares = new HashSet<int>();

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

        lineDetector = new GridLineDetector(pendingSquares);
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
            // While a clear is still playing, its squares look occupied.
            // That clear runs the callback itself once the grid is up to date.
            if (pendingSquares.Count == 0) onClearCompleted?.Invoke();
            return;
        }

        BonusManager.Instance?.CycleBonusColor();

        HashSet<int> squareIndicesToClear = indexCollector.Collect(grid, completedRows, completedColumns, completedBoxes);
        squareIndicesToClear.ExceptWith(pendingSquares);
        HashSet<int> bonusSquares = lineDetector.GetBonusColorSquares(grid, BonusManager.Instance.currentColorIndex);
        int bonusCount = 0;

        foreach (int index in bonusSquares)
        {
            if (!pendingSquares.Contains(index) && squareIndicesToClear.Add(index))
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

        pendingSquares.UnionWith(squareIndicesToClear);
        StartCoroutine(clearBlinkHandler.ClearSquaresWithDelay(squareIndicesToClear, grid, () =>
        {
            pendingSquares.ExceptWith(squareIndicesToClear);
            if (pendingSquares.Count == 0) onClearCompleted?.Invoke();
        }));
    }
}