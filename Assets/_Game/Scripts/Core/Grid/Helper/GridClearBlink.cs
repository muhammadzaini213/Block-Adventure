using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridClearBlink
{
    [Header("Clear Settings")]
    [Tooltip("Delay in seconds before cleared squares visually disappear after a line completes.")]
    [SerializeField] private float clearDelay = 0.15f;

    // ============ VARIABLES ============

    [Tooltip("How many times the squares blink before disappearing.")]
    [SerializeField] private int blinkCount = 3;

    [Tooltip("Duration in seconds of each individual blink on/off cycle.")]
    [SerializeField] private float blinkInterval = 0.1f;


    // ============ CLEARING ============

    public IEnumerator ClearSquaresWithDelay(HashSet<int> indicesToClear, Grid grid)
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