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

        // Hitung offset center shape, sama persis dengan logika di ShapePlacementHandler.
        int minCol = int.MaxValue, maxCol = int.MinValue;
        int minRow = int.MaxValue, maxRow = int.MinValue;

        foreach (Vector2Int cell in activeCells)
        {
            if (cell.x < minCol) minCol = cell.x;
            if (cell.x > maxCol) maxCol = cell.x;
            if (cell.y < minRow) minRow = cell.y;
            if (cell.y > maxRow) maxRow = cell.y;
        }

        int centerColOffset = Mathf.RoundToInt((minCol + maxCol) * 0.5f) - minCol;
        int centerRowOffset = Mathf.RoundToInt((minRow + maxRow) * 0.5f) - minRow;

        // Coba setiap cell grid sebagai anchor, lalu simulasikan placement-nya.
        for (int anchorRow = 0; anchorRow < grid.Rows; anchorRow++)
        {
            for (int anchorCol = 0; anchorCol < grid.Columns; anchorCol++)
            {
                if (CanPlaceAtAnchor(grid, activeCells, minCol, minRow, centerColOffset, centerRowOffset, anchorCol, anchorRow))
                {
                    return true;
                }
            }
        }

        return false;
    }

    public bool HasAnyValidPlacementForAll(Grid grid, List<ShapeData> availableShapes)
    {
        // Game over hanya terjadi jika SEMUA shape yang tersedia tidak bisa dipasang di mana pun.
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
            GridSquare square = grid.GridSquares[flatIndex].GetComponent<GridSquare>();

            if (square == null || square.IsOccupied) return false;
        }

        return true;
    }
}