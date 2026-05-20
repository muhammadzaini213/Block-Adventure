using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ShapePlacementHandler : MonoBehaviour, IPointerDownHandler, IDragHandler, IEndDragHandler
{
    // ============ VARIABLES ============

    [Header("Validation Colors")]
    [Tooltip("The tint color applied to each shape block when its target grid slot is empty and safe to place.")]
    [SerializeField] private Color shapeValidColor = Color.white;

    [Tooltip("The tint color applied to each shape block individually when its target grid slot is already occupied.")]
    [SerializeField] private Color shapeInvalidColor = Color.red;

    [SerializeField] private AudioClip placementSound;
    [SerializeField] [Range(0f, 10f)] private float placementVolume = 2f;

    private Draggable draggableComponent;
    private Shape shapeComponent;
    private Grid targetGrid;
    private List<GridSquare> highlightedSquares = new List<GridSquare>();
    private Image[] childImages;
    private ScoreManager scoreManager;
    private GridCompleteChecker gridChecker;

    // ============ STRUCTS ============

    private struct EvaluationResult
    {
        public List<GridSquare> Squares;
        public List<bool> ConflictFlags;
        public bool IsFullyValid;
    }

    // ============ UNITY EVENTS ============

    private void Awake()
    {
        draggableComponent = GetComponent<Draggable>();
        shapeComponent = GetComponent<Shape>();

        targetGrid = GameObject.FindGameObjectWithTag("Grid")?.GetComponent<Grid>();
        scoreManager = Object.FindFirstObjectByType<ScoreManager>();

        gridChecker = GameObject.FindGameObjectWithTag("Grid")?.GetComponent<GridCompleteChecker>();
        if (gridChecker == null)
        {
            Debug.LogWarning("Cant find GridCompleteChecker reference for Shape. Make sure there's a GameObject with tag 'Grid' and a GridCompleteChecker component in the scene.");
        }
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

        EvaluationResult result = EvaluateHoveredSquares();

        if (result.Squares == null) return;

        ApplyPerBlockColors(result.ConflictFlags);

        foreach (GridSquare square in result.Squares)
        {
            square.UpdateHoverState(
                validHoverColor: new Color(0.4f, 1f, 0.4f, 1f),
                conflictColor: new Color(1f, 0.3f, 0.3f, 1f)
            );
            highlightedSquares.Add(square);
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (targetGrid != null && shapeComponent != null && shapeComponent.CurrentShapeData != null)
        {
            EvaluationResult result = EvaluateHoveredSquares();

            if (result.Squares != null && result.IsFullyValid)
            {
                foreach (GridSquare square in result.Squares)
                {
                    square.PlaceShapeBlock(BonusManager.Instance.currentBonusColorSprite, BonusManager.Instance.currentColorIndex);
                }

                scoreManager?.ReportPlacement(result.Squares.Count);

                SfxPlayer.Instance.PlayUISfx(placementSound, placementVolume);

                BlockOptionSlot parentSlot = GetComponentInParent<BlockOptionSlot>();
                BlockOptionManager manager = Object.FindFirstObjectByType<BlockOptionManager>();

                if (manager != null && parentSlot != null)
                {
                    manager.OnShapePlacedSuccessfully(parentSlot);

                    gridChecker.RunLineCheck(onClearCompleted: () =>
                    {
                        GameOverChecker gameOverChecker = Object.FindFirstObjectByType<GameOverChecker>();
                        gameOverChecker?.RunGameOverCheck();
                    });
                }

                Destroy(gameObject);
                return;
            }
        }

        ClearPreviousHighlights();
        ResetShapeColor();
        transform.localPosition = Vector3.zero;
    }

    // ============ LOGIC ============

    private void ApplyPerBlockColors(List<bool> conflictFlags)
    {
        if (childImages == null || conflictFlags == null) return;

        for (int i = 0; i < childImages.Length && i < conflictFlags.Count; i++)
        {
            if (childImages[i] != null)
            {
                childImages[i].color = conflictFlags[i] ? shapeInvalidColor : shapeValidColor;
            }
        }
    }

    private void ResetShapeColor()
    {
        if (childImages == null) return;

        foreach (Image img in childImages)
        {
            if (img != null) img.color = Color.white;
        }
    }

    private EvaluationResult EvaluateHoveredSquares()
    {
        EvaluationResult empty = new EvaluationResult { Squares = null };

        GridSquare anchorSquare = DetectSquareUnderPivot();
        if (anchorSquare == null) return empty;

        int anchorIndex = GetGridSquareIndex(anchorSquare);
        if (anchorIndex == -1) return empty;

        int anchorCol = anchorIndex % targetGrid.Columns;
        int anchorRow = anchorIndex / targetGrid.Columns;

        ShapeData data = shapeComponent.CurrentShapeData;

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

        if (!hasActiveCells) return empty;

        int centerColOffset = Mathf.RoundToInt((minCol + maxCol) * 0.5f) - minCol;
        int centerRowOffset = Mathf.RoundToInt((minRow + maxRow) * 0.5f) - minRow;

        int baseGridCol = anchorCol - centerColOffset;
        int baseGridRow = anchorRow - centerRowOffset;

        List<GridSquare> squares = new List<GridSquare>();
        List<bool> conflictFlags = new List<bool>();
        bool hasConflict = false;

        for (int r = 0; r < data.Rows; r++)
        {
            for (int c = 0; c < data.Columns; c++)
            {
                if (!data.GetCellState(c, r)) continue;

                int localColOffset = c - minCol;
                int localRowOffset = r - minRow;

                int targetCol = baseGridCol + localColOffset;
                int targetRow = baseGridRow + localRowOffset;

                if (targetCol < 0 || targetCol >= targetGrid.Columns ||
                    targetRow < 0 || targetRow >= targetGrid.Rows) return empty;

                int flatIndex = targetRow * targetGrid.Columns + targetCol;
                if (flatIndex < 0 || flatIndex >= targetGrid.GridSquares.Count) return empty;

                GridSquare targetSquare = targetGrid.GridSquares[flatIndex].GetComponent<GridSquare>();

                bool isConflict = targetSquare.IsOccupied;
                if (isConflict) hasConflict = true;

                squares.Add(targetSquare);
                conflictFlags.Add(isConflict);
            }
        }

        return new EvaluationResult
        {
            Squares = squares,
            ConflictFlags = conflictFlags,
            IsFullyValid = !hasConflict
        };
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
            if (square != null) square.RevertHoverState();
        }
        highlightedSquares.Clear();
    }
}