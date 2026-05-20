using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridClearBlink
{
    // ============ VARIABLES ============

    private int blinkCount = 3;
    private float blinkInterval = 0.1f;
    private float clearDelay = 0.15f;

    // ============ PUBLIC API ============

    public IEnumerator ClearSquaresWithDelay(HashSet<int> indicesToClear, Grid grid, Action onCompleted = null)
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
            Debug.Log($"[GridClearBlink] Cleared square {square.gameObject.name}.");
        }

        // Semua square sudah benar-benar di-clear sebelum callback dipanggil.
        onCompleted?.Invoke();
        BonusManager.Instance?.CycleBonusColor();
    }

    // ============ LOGIC ============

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