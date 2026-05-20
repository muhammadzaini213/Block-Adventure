using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Grid : MonoBehaviour
{
    // ============ VARIABLES ============

    [Header("Grid Dimensions")]
    [Tooltip("Number of individual columns in the grid (e.g., 9 for standard Sudoku).")]
    [SerializeField] private int columns = 9;

    [Tooltip("Number of individual rows in the grid (e.g., 9 for standard Sudoku).")]
    [SerializeField] private int rows = 9;

    [Header("Spacing Settings")]
    [Tooltip("Additional gap applied between 3x3 block sub-grids.")]
    [SerializeField] private float squaresGap = 10f;

    [Tooltip("The manual padding offset added between every individual single square cell.")]
    [SerializeField] private float everySquareOffset = 2f;

    [Header("Prefabs & Layout")]
    [Tooltip("The atomic GridSquare UI prefab to spawn (Should represent a single cell, NOT a 3x3 block).")]
    [SerializeField] private GameObject gridSquare;

    private List<GameObject> _gridSquares = new List<GameObject>();

    // ============ PUBLIC PROPERTIES ============

    public IReadOnlyList<GameObject> GridSquares => _gridSquares;
    public int Columns => columns;
    public int Rows => rows;

    // ============ UNITY EVENTS ============
    void Start()
    {
        CreateGrid();
    }

    // ============ LOGIC ============

    private void CreateGrid()
    {
        if (gridSquare == null)
        {
            Debug.LogError("Grid: Grid Square prefab is missing! Please assign it in the Inspector.", this);
            return;
        }

        SpawnGridSquares();
        SetGridSquaresPositionsAndSizes();
    }

    private void SpawnGridSquares()
    {
        for (var row = 0; row < rows; ++row)
        {
            for (var column = 0; column < columns; ++column)
            {
                GameObject spawnedSquare = Instantiate(gridSquare, this.transform) as GameObject;

                GridSquare squareComponent = spawnedSquare.GetComponent<GridSquare>();
                if (squareComponent != null)
                {
                    int blockX = column / 3;
                    int blockY = row / 3;
                    bool useFirstColor = (blockX + blockY) % 2 == 0;

                    squareComponent.SetImage(useFirstColor);
                }

                _gridSquares.Add(spawnedSquare);
            }
        }
    }

    private void SetGridSquaresPositionsAndSizes()
    {
        if (_gridSquares.Count == 0) return;

        RectTransform gridRectTransform = GetComponent<RectTransform>();
        if (gridRectTransform == null)
        {
            Debug.LogError("Grid: The Grid script must be placed on a GameObject with a RectTransform (UI Object).", this);
            return;
        }

        int structuralGapsX = (columns > 0) ? (columns - 1) / 3 : 0;
        float totalGapsX = structuralGapsX * squaresGap;
        float totalOffsetsX = (columns - 1) * everySquareOffset;
        float availableWidth = gridRectTransform.rect.width - totalGapsX - totalOffsetsX;
        float squareWidth = availableWidth / columns;

        int structuralGapsY = (rows > 0) ? (rows - 1) / 3 : 0;
        float totalGapsY = structuralGapsY * squaresGap;
        float totalOffsetsY = (rows - 1) * everySquareOffset;
        float availableHeight = gridRectTransform.rect.height - totalGapsY - totalOffsetsY;
        float squareHeight = availableHeight / rows;

        float squareSize = Mathf.Min(squareWidth, squareHeight);

        int column_number = 0;
        int row_number = 0;

        foreach (GameObject square in _gridSquares)
        {
            if (column_number >= columns)
            {
                column_number = 0;
                row_number++;
            }

            RectTransform squareRT = square.GetComponent<RectTransform>();
            if (squareRT != null)
            {
                squareRT.anchorMin = new Vector2(0, 1);
                squareRT.anchorMax = new Vector2(0, 1);
                squareRT.pivot = new Vector2(0, 1);

                GridSquare squareComponent = square.GetComponent<GridSquare>();
                if (squareComponent != null)
                {
                    squareComponent.SetSquareSize(new Vector2(squareSize, squareSize), 1f);
                }
            }

            int blockX = column_number / 3;
            int blockY = row_number / 3;

            float posX = (column_number * squareSize) + (column_number * everySquareOffset) + (blockX * squaresGap);
            float posY = (row_number * squareSize) + (row_number * everySquareOffset) + (blockY * squaresGap);

            squareRT.anchoredPosition = new Vector2(posX, -posY);

            column_number++;
        }
    }

}