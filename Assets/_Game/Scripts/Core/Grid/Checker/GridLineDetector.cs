using System.Collections.Generic;
using UnityEngine;

public class GridLineDetector
{
    // Squares that are already scored and still blinking. A line only counts
    // when it contains at least one square outside this set.
    private readonly HashSet<int> pendingSquares;

    public GridLineDetector(HashSet<int> pendingSquares)
    {
        this.pendingSquares = pendingSquares;
    }

    // ============ LOGIC ============

    public List<int> GetCompletedRows(Grid grid)
    {
        List<int> completedRows = new List<int>();
        IReadOnlyList<GameObject> squares = grid.GridSquares;
        int columns = grid.Columns;
        int rows = grid.Rows;

        for (int row = 0; row < rows; row++)
        {
            bool rowComplete = true;
            bool hasNewSquare = false;

            for (int col = 0; col < columns; col++)
            {
                GridSquare square = squares[row * columns + col].GetComponent<GridSquare>();
                if (square == null || !square.IsOccupied) { rowComplete = false; break; }
                if (!pendingSquares.Contains(row * columns + col)) hasNewSquare = true;
            }

            if (rowComplete && hasNewSquare)
            {
                completedRows.Add(row);
                Debug.Log($"[GridLineDetector] Row {row} is fully complete.");
            }
        }

        return completedRows;
    }

    public List<int> GetCompletedColumns(Grid grid)
    {
        List<int> completedColumns = new List<int>();
        IReadOnlyList<GameObject> squares = grid.GridSquares;
        int columns = grid.Columns;
        int rows = grid.Rows;

        for (int col = 0; col < columns; col++)
        {
            bool columnComplete = true;
            bool hasNewSquare = false;

            for (int row = 0; row < rows; row++)
            {
                GridSquare square = squares[row * columns + col].GetComponent<GridSquare>();
                if (square == null || !square.IsOccupied) { columnComplete = false; break; }
                if (!pendingSquares.Contains(row * columns + col)) hasNewSquare = true;
            }

            if (columnComplete && hasNewSquare)
            {
                completedColumns.Add(col);
                Debug.Log($"[GridLineDetector] Column {col} is fully complete.");
            }
        }

        return completedColumns;
    }

    public List<int> GetCompletedBoxes(Grid grid)
    {
        List<int> completedBoxes = new List<int>();
        IReadOnlyList<GameObject> squares = grid.GridSquares;
        int columns = grid.Columns;

        for (int boxRow = 0; boxRow < 3; boxRow++)
        {
            for (int boxCol = 0; boxCol < 3; boxCol++)
            {
                bool boxComplete = true;
                bool hasNewSquare = false;

                for (int localRow = 0; localRow < 3; localRow++)
                {
                    for (int localCol = 0; localCol < 3; localCol++)
                    {
                        int index = ((boxRow * 3) + localRow) * columns + ((boxCol * 3) + localCol);
                        GridSquare square = squares[index].GetComponent<GridSquare>();

                        if (square == null || !square.IsOccupied) { boxComplete = false; break; }
                        if (!pendingSquares.Contains(index)) hasNewSquare = true;
                    }

                    if (!boxComplete) break;
                }

                if (boxComplete && hasNewSquare)
                {
                    int boxIndex = boxRow * 3 + boxCol;
                    completedBoxes.Add(boxIndex);
                    Debug.Log($"[GridLineDetector] Box {boxIndex} (block row {boxRow}, block col {boxCol}) is fully complete.");
                }
            }
        }

        return completedBoxes;
    }

    public HashSet<int> GetBonusColorSquares(Grid grid, int bonusColorIndex)
    {
        HashSet<int> bonusSquares = new HashSet<int>();
        IReadOnlyList<GameObject> squares = grid.GridSquares;

        for (int i = 0; i < squares.Count; i++)
        {
            GridSquare square = squares[i].GetComponent<GridSquare>();
            if (square != null && square.IsOccupied && square.currentBonusColorIndex == bonusColorIndex)
            {
                bonusSquares.Add(i);
            }
        }

        return bonusSquares;
    }
}