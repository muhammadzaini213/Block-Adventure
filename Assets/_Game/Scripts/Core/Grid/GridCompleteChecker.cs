using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridCompleteChecker : MonoBehaviour
{
    // ============ VARIABLES ============


    [Header("Clear Settings")]
    [Tooltip("Delay in seconds before cleared squares visually disappear after a line completes.")]
    [SerializeField] private float clearDelay = 0.15f;
    private Grid grid;

    // ============ UNITY EVENTS ============
    void Awake()
    {
        grid = GetComponent<Grid>();
        if (grid == null)
        {
            Debug.LogWarning("Cant find Grid reference for Shape. Make sure there's a GameObject with tag 'Grid' and a Grid component in the scene.");
        }
    }

    void Start()
    {
        if (grid == null)
        {
            Debug.LogError("CompleteChecker: Grid reference is missing! Please assign it in the Inspector.", this);
        }
    }

    // ============ PUBLIC API ============

    public void RunLineCheck()
    {
        if (grid == null) return;

        List<int> completedRows = GetCompletedRows();
        List<int> completedColumns = GetCompletedColumns();

        if (completedRows.Count == 0 && completedColumns.Count == 0) return;

        HashSet<int> squareIndicesToClear = CollectSquareIndices(completedRows, completedColumns);

        StartCoroutine(ClearSquaresWithDelay(squareIndicesToClear));
    }

    // ============ LINE DETECTION ============

    private List<int> GetCompletedRows()
    {
        List<int> completedRows = new List<int>();
        IReadOnlyList<GameObject> squares = grid.GridSquares;
        int columns = grid.Columns;
        int rows = grid.Rows;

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
        int rows = grid.Rows;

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

    // ============ INDEX COLLECTION ============

    private HashSet<int> CollectSquareIndices(List<int> completedRows, List<int> completedColumns)
    {
        HashSet<int> indices = new HashSet<int>();
        int columns = grid.Columns;
        int rows = grid.Rows;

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

        return indices;
    }

    // ============ CLEARING ============

    private IEnumerator ClearSquaresWithDelay(HashSet<int> indicesToClear)
    {
        yield return new WaitForSeconds(clearDelay);

        IReadOnlyList<GameObject> squares = grid.GridSquares;

        foreach (int index in indicesToClear)
        {
            GridSquare square = squares[index].GetComponent<GridSquare>();

            if (square != null)
            {
                square.ClearOccupiedState();
                Debug.Log($"[CompleteChecker] Cleared square at index {index}.");
            }
        }
    }
}