using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ShapePlacementHandler : MonoBehaviour, IPointerDownHandler, IDragHandler, IEndDragHandler
{
    // ============ VARIABLES ============

    [Header("Validation Colors")]
    [Tooltip("The tint color applied to the dragged shape when the placement position is safe and valid.")]
    [SerializeField] private Color shapeValidColor = Color.white;

    [Header("Validation Colors")]
    [Tooltip("The tint color applied to the dragged shape when hovering over occupied or out-of-bounds grid squares.")]
    [SerializeField] private Color shapeInvalidColor = Color.red;

    private Draggable draggableComponent;
    private Shape shapeComponent;
    private Grid targetGrid;
    private List<GridSquare> highlightedSquares = new List<GridSquare>();
    private Image[] childImages;

    // ============ UNITY EVENTS ============

    private void Awake()
    {
        draggableComponent = GetComponent<Draggable>();
        shapeComponent = GetComponent<Shape>();
        targetGrid = GameObject.FindGameObjectWithTag("Grid")?.GetComponent<Grid>();
    }

    // ============ INTERACTIVE UI LOGIC ============

    public void OnPointerDown(PointerEventData eventData)
    {
        childImages = GetComponentsInChildren<Image>();
    }

    public void OnDrag(PointerEventData eventData)
    {
        ClearPreviousHighlights();

        if (targetGrid == null || shapeComponent == null || shapeComponent.CurrentShapeData == null) return;

        List<GridSquare> targetSquares = EvaluateHoveredSquares();
        
        if (targetSquares != null)
        {
            SetShapeColor(shapeValidColor);

            foreach (GridSquare square in targetSquares)
            {
                square.UpdateHoverState(Color.white);
                highlightedSquares.Add(square);
            }
        }
        else
        {
            SetShapeColor(shapeInvalidColor);
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (targetGrid != null && shapeComponent != null && shapeComponent.CurrentShapeData != null)
        {
            List<GridSquare> targetSquares = EvaluateHoveredSquares();
            if (targetSquares != null)
            {
                foreach (GridSquare square in targetSquares)
                {
                    square.PlaceShapeBlock();
                }

                BlockOptionSlot parentSlot = GetComponentInParent<BlockOptionSlot>();
                BlockOptionManager manager = Object.FindFirstObjectByType<BlockOptionManager>();
                
                if (manager != null && parentSlot != null)
                {
                    manager.OnShapePlacedSuccessfully(parentSlot);
                }

                Destroy(gameObject);
                return;
            }
        }

        ClearPreviousHighlights();
        SetShapeColor(Color.white);
        transform.localPosition = Vector3.zero;
    }

    // ============ LOGIC ============

    private void SetShapeColor(Color targetColor)
    {
        if (childImages == null) return;

        foreach (Image img in childImages)
        {
            if (img != null)
            {
                img.color = targetColor;
            }
        }
    }

    private List<GridSquare> EvaluateHoveredSquares()
    {
        GridSquare anchorSquare = DetectSquareUnderPivot();
        if (anchorSquare == null) return null;

        int anchorIndex = GetGridSquareIndex(anchorSquare);
        if (anchorIndex == -1) return null;

        int anchorCol = anchorIndex % 9;
        int anchorRow = anchorIndex / 9;

        ShapeData data = shapeComponent.CurrentShapeData;
        List<GridSquare> matchingSquares = new List<GridSquare>();

        int minCol = int.MaxValue;
        int maxCol = int.MinValue;
        int minRow = int.MaxValue;
        int maxRow = int.MinValue;
        bool hasActiveCells = false;

        for (int r = 0; r < data.Rows; r++)
        {
            for (int c = 0; c < data.Columns; c++)
            {
                if (data.GetCellState(c, r))
                {
                    if (c < minCol) minCol = c;
                    if (c > maxCol) maxCol = c;
                    if (r < minRow) minRow = r;
                    if (r > maxRow) maxRow = r;
                    hasActiveCells = true;
                }
            }
        }

        if (!hasActiveCells) return null;

        int centerColOffset = Mathf.RoundToInt((minCol + maxCol) * 0.5f) - minCol;
        int centerRowOffset = Mathf.RoundToInt((minRow + maxRow) * 0.5f) - minRow;

        int baseGridCol = anchorCol - centerColOffset;
        int baseGridRow = anchorRow - centerRowOffset;

        for (int r = 0; r < data.Rows; r++)
        {
            for (int c = 0; c < data.Columns; c++)
            {
                if (data.GetCellState(c, r))
                {
                    int localColOffset = c - minCol;
                    int localRowOffset = r - minRow;

                    int targetCol = baseGridCol + localColOffset;
                    int targetRow = baseGridRow + localRowOffset;

                    if (targetCol >= 9 || targetRow >= 9 || targetCol < 0 || targetRow < 0) return null;

                    int flatIndex = targetRow * 9 + targetCol;
                    if (flatIndex < 0 || flatIndex >= targetGrid.GridSquares.Count) return null;

                    GridSquare targetSquare = targetGrid.GridSquares[flatIndex].GetComponent<GridSquare>();
                    
                    if (targetSquare.IsOccupied) return null;

                    matchingSquares.Add(targetSquare);
                }
            }
        }

        return matchingSquares;
    }

    private GridSquare DetectSquareUnderPivot()
    {
        PointerEventData pointerData = new PointerEventData(EventSystem.current)
        {
            position = transform.position
        };

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointerData, results);

        foreach (RaycastResult result in results)
        {
            GridSquare square = result.gameObject.GetComponent<GridSquare>();
            if (square != null) return square;
        }

        return null;
    }

    private int GetGridSquareIndex(GridSquare square)
    {
        for (int i = 0; i < targetGrid.GridSquares.Count; i++)
        {
            if (targetGrid.GridSquares[i] == square.gameObject) return i;
        }
        return -1;
    }

    private void ClearPreviousHighlights()
    {
        foreach (GridSquare square in highlightedSquares)
        {
            if (square != null)
            {
                square.RevertHoverState();
            }
        }
        highlightedSquares.Clear();
    }
}