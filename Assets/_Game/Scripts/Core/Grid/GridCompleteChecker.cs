using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridCompleteChecker : MonoBehaviour
{
    // ============ VARIABLES ============

    [Header("Clear Settings")]
    [Tooltip("Delay in seconds before cleared squares visually disappear after a line completes.")]
    [SerializeField] private float clearDelay = 0.15f;

    [Tooltip("How many times the squares blink before disappearing.")]
    [SerializeField] private int blinkCount = 3;

    [Tooltip("Duration in seconds of each individual blink on/off cycle.")]
    [SerializeField] private float blinkInterval = 0.1f;

    private Grid grid;

    // ============ UNITY EVENTS ============

    void Awake()
    {
        grid = GetComponent<Grid>();
        if (grid == null)
        {
            Debug.LogWarning("GridCompleteChecker: Grid component not found on the same GameObject.");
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

    public void RunLineCheck()
    {
        if (grid == null) return;

        List<int> completedRows    = GetCompletedRows();
        List<int> completedColumns = GetCompletedColumns();
        List<int> completedBoxes   = GetCompletedBoxes();

        if (completedRows.Count == 0 && completedColumns.Count == 0 && completedBoxes.Count == 0) return;

        HashSet<int> squareIndicesToClear = CollectSquareIndices(completedRows, completedColumns, completedBoxes);

        StartCoroutine(ClearSquaresWithDelay(squareIndicesToClear));
    }

    // ============ LINE DETECTION ============

    private List<int> GetCompletedRows()
    {
        List<int> completedRows = new List<int>();
        IReadOnlyList<GameObject> squares = grid.GridSquares;
        int columns = grid.Columns;
        int rows    = grid.Rows;

        for (int row = 0; row < rows; row++)
        {
            bool rowComplete = true;

            for (int col = 0; col < columns; col++)
            {
                int index = row * columns + col;
                GridSquare square = squares[index].GetComponent<GridSquare>();

                if (square == null || !square.IsOccupied)
                {
                    rowComplete = false;
                    break;
                }
            }

            if (rowComplete)
            {
                completedRows.Add(row);
                Debug.Log($"[CompleteChecker] Row {row} is fully complete.");
            }
        }

        return completedRows;
    }

    private List<int> GetCompletedColumns()
    {
        List<int> completedColumns = new List<int>();
        IReadOnlyList<GameObject> squares = grid.GridSquares;
        int columns = grid.Columns;
        int rows    = grid.Rows;

        for (int col = 0; col < columns; col++)
        {
            bool columnComplete = true;

            for (int row = 0; row < rows; row++)
            {
                int index = row * columns + col;
                GridSquare square = squares[index].GetComponent<GridSquare>();

                if (square == null || !square.IsOccupied)
                {
                    columnComplete = false;
                    break;
                }
            }

            if (columnComplete)
            {
                completedColumns.Add(col);
                Debug.Log($"[CompleteChecker] Column {col} is fully complete.");
            }
        }

        return completedColumns;
    }

    private List<int> GetCompletedBoxes()
    {
        List<int> completedBoxes = new List<int>();
        IReadOnlyList<GameObject> squares = grid.GridSquares;
        int columns = grid.Columns;

        for (int boxRow = 0; boxRow < 3; boxRow++)
        {
            for (int boxCol = 0; boxCol < 3; boxCol++)
            {
                bool boxComplete = true;

                // Periksa semua 9 cell di dalam box ini.
                for (int localRow = 0; localRow < 3; localRow++)
                {
                    for (int localCol = 0; localCol < 3; localCol++)
                    {
                        int gridCol = (boxCol * 3) + localCol;
                        int gridRow = (boxRow * 3) + localRow;
                        int index   = gridRow * columns + gridCol;

                        GridSquare square = squares[index].GetComponent<GridSquare>();

                        if (square == null || !square.IsOccupied)
                        {
                            boxComplete = false;
                            break;
                        }
                    }

                    if (!boxComplete) break;
                }

                if (boxComplete)
                {
                    int boxIndex = boxRow * 3 + boxCol;
                    completedBoxes.Add(boxIndex);
                    Debug.Log($"[CompleteChecker] Box {boxIndex} (at block row {boxRow}, block col {boxCol}) is fully complete.");
                }
            }
        }

        return completedBoxes;
    }

    // ============ INDEX COLLECTION ============

    private HashSet<int> CollectSquareIndices(List<int> completedRows, List<int> completedColumns, List<int> completedBoxes)
    {
        HashSet<int> indices = new HashSet<int>();
        int columns = grid.Columns;
        int rows    = grid.Rows;

        foreach (int row in completedRows)
        {
            for (int col = 0; col < columns; col++)
            {
                indices.Add(row * columns + col);
            }
        }

        foreach (int col in completedColumns)
        {
            for (int row = 0; row < rows; row++)
            {
                indices.Add(row * columns + col);
            }
        }

        foreach (int boxIndex in completedBoxes)
        {
            int boxRow = boxIndex / 3;
            int boxCol = boxIndex % 3;

            for (int localRow = 0; localRow < 3; localRow++)
            {
                for (int localCol = 0; localCol < 3; localCol++)
                {
                    int gridCol   = (boxCol * 3) + localCol;
                    int gridRow   = (boxRow * 3) + localRow;
                    int flatIndex = gridRow * columns + gridCol;

                    indices.Add(flatIndex);
                }
            }
        }

        return indices;
    }

    // ============ CLEARING ============

    private IEnumerator ClearSquaresWithDelay(HashSet<int> indicesToClear)
    {
        yield return new WaitForSeconds(clearDelay);

        IReadOnlyList<GameObject> squares = grid.GridSquares;

        List<GridSquare> targetSquares = new List<GridSquare>();
        foreach (int index in indicesToClear)
        {
            GridSquare square = squares[index].GetComponent<GridSquare>();
            if (square != null) targetSquares.Add(square);
        }

        for (int i = 0; i < blinkCount; i++)
        {
            SetSquaresVisibility(targetSquares, false);
            yield return new WaitForSeconds(blinkInterval);

            SetSquaresVisibility(targetSquares, true);
            yield return new WaitForSeconds(blinkInterval);
        }

        foreach (GridSquare square in targetSquares)
        {
            square.ClearOccupiedState();
            Debug.Log($"[CompleteChecker] Cleared square {square.gameObject.name}.");
        }
    }

    private void SetSquaresVisibility(List<GridSquare> squares, bool visible)
    {
        foreach (GridSquare square in squares)
        {
            if (square != null && square.NormalImage != null)
            {
                Color c = square.NormalImage.color;
                c.a = visible ? 1f : 0f;
                square.NormalImage.color = c;
            }
        }
    }
}