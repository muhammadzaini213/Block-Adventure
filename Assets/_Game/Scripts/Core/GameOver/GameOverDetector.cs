using System.Collections.Generic;
using UnityEngine;

public class GameOverDetector
{
    // ============ LOGIC ============

    public bool HasAnyValidPlacement(Grid grid, ShapeData shapeData)
    {
        if (shapeData == null) return false;

        List<Vector2Int> activeCells = GetActiveCells(shapeData);
        if (activeCells.Count == 0) return false;

        int minCol = int.MaxValue, maxCol = int.MinValue;
        int minRow = int.MaxValue, maxRow = int.MinValue;

        foreach (Vector2Int cell in activeCells)
        {
            if (cell.x < minCol) minCol = cell.x;
            if (cell.x > maxCol) maxCol = cell.x;
            if (cell.y < minRow) minRow = cell.y;
            if (cell.y > maxRow) maxRow = cell.y;
        }

        int shapeWidth = (maxCol - minCol) + 1;
        int shapeHeight = (maxRow - minRow) + 1;

        // Iterasi semua kemungkinan posisi top-left yang muat di dalam grid,
        // tanpa melibatkan center offset sama sekali sehingga tidak ada rounding ambiguity.
        for (int startRow = 0; startRow <= grid.Rows - shapeHeight; startRow++)
        {
            for (int startCol = 0; startCol <= grid.Columns - shapeWidth; startCol++)
            {
                if (CanPlaceAtTopLeft(grid, activeCells, minCol, minRow, startCol, startRow))
                {
                    Debug.Log($"[GameOverDetector] '{shapeData.name}' fits at topLeft row={startRow} col={startCol}");
                    return true;
                }
            }
        }

        return false;
    }

    private bool CanPlaceAtTopLeft(Grid grid, List<Vector2Int> activeCells, int minCol, int minRow, int startCol, int startRow)
    {
        foreach (Vector2Int cell in activeCells)
        {
            int targetCol = startCol + (cell.x - minCol);
            int targetRow = startRow + (cell.y - minRow);

            // Bounds sudah dijamin oleh loop range, tapi guard tetap disimpan untuk safety.
            if (targetCol < 0 || targetCol >= grid.Columns ||
                targetRow < 0 || targetRow >= grid.Rows) return false;

            int flatIndex = targetRow * grid.Columns + targetCol;
            GridSquare square = grid.GridSquares[flatIndex].GetComponent<GridSquare>();

            if (square == null || square.IsOccupied) return false;
        }

        return true;
    }

    public bool HasAnyValidPlacementForAll(Grid grid, List<ShapeData> availableShapes)
    {
        foreach (ShapeData shape in availableShapes)
        {
            if (HasAnyValidPlacement(grid, shape)) return false;
        }

        return true;
    }

    // ============ HELPERS ============

    private List<Vector2Int> GetActiveCells(ShapeData shapeData)
    {
        List<Vector2Int> cells = new List<Vector2Int>();

        for (int r = 0; r < shapeData.Rows; r++)
        {
            for (int c = 0; c < shapeData.Columns; c++)
            {
                if (shapeData.GetCellState(c, r))
                {
                    cells.Add(new Vector2Int(c, r));
                }
            }
        }

        return cells;
    }

    private bool CanPlaceAtAnchor(Grid grid, List<Vector2Int> activeCells, int minCol, int minRow, int centerColOffset, int centerRowOffset, int anchorCol, int anchorRow)
    {
        int baseGridCol = anchorCol - centerColOffset;
        int baseGridRow = anchorRow - centerRowOffset;

        foreach (Vector2Int cell in activeCells)
        {
            int localColOffset = cell.x - minCol;
            int localRowOffset = cell.y - minRow;

            int targetCol = baseGridCol + localColOffset;
            int targetRow = baseGridRow + localRowOffset;

            if (targetCol < 0 || targetCol >= grid.Columns ||
                targetRow < 0 || targetRow >= grid.Rows) return false;

            int flatIndex = targetRow * grid.Columns + targetCol;

            if (flatIndex < 0 || flatIndex >= grid.GridSquares.Count) return false;

            int verifyCol = flatIndex % grid.Columns;
            int verifyRow = flatIndex / grid.Columns;
            if (verifyCol != targetCol || verifyRow != targetRow) return false;

            GridSquare square = grid.GridSquares[flatIndex].GetComponent<GridSquare>();
            if (square == null || square.IsOccupied) return false;
        }

        return true;
    }
}