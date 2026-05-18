using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class Shape : MonoBehaviour
{
    // ============ VARIABLES ============

    [Header("UI Generation Settings")]
    [Tooltip("The UI Prefab (e.g., ShapeSquare) instantiated for every active grid cell.")]
    [SerializeField] private GameObject uiPrefab;

    [Header("Shape Data Configuration")]
    [Tooltip("The matrix data structure of the block shape to be generated.")]
    [SerializeField] private ShapeData shapeData;

    private Grid mainGridReference;

    // ============ PROPERTIES ============
    
    public ShapeData CurrentShapeData
    {
        get => shapeData;
        set => shapeData = value;
    }

    // ============ UNITY EVENTS ============
    
    private void Awake()
    {
        mainGridReference = GameObject.FindGameObjectWithTag("Grid")?.GetComponent<Grid>();
        if (mainGridReference == null)
        {
            Debug.LogWarning("Cant find Grid reference for Shape. Make sure there's a GameObject with tag 'Grid' and a Grid component in the scene.");
        }
    }

    private void Start()
    {
        Invoke(nameof(SetupAndGenerate), 0.04f);
    }

    // ============ LOGIC ============

    private void SetupAndGenerate()
    {
        ConfigureLifecycleAndLayout();
        GenerateShape();
    }

    private void ConfigureLifecycleAndLayout()
    {
        RectTransform rectTransform = GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.anchoredPosition = Vector2.zero;
        }
    }

    public void GenerateShape()
    {
        ClearGeneratedObjects();

        if (uiPrefab == null)
        {
            Debug.LogWarning("Shape: UI Prefab (ShapeSquare) is missing!");
            return;
        }

        if (shapeData == null)
        {
            Debug.LogWarning("Shape: ShapeData is missing!");
            return;
        }

        RectTransform parentRect = GetComponent<RectTransform>();
        Vector2 finalCellSize = new Vector2(100f, 100f); 
        float spacingOffset = 2f; 

        if (mainGridReference != null && mainGridReference.GridSquares.Count > 0)
        {
            GameObject sampleSquare = mainGridReference.GridSquares[0];
            RectTransform sampleRect = sampleSquare.GetComponent<RectTransform>();
            if (sampleRect != null)
            {
                finalCellSize = sampleRect.sizeDelta;
            }
        }

        int totalColumns = shapeData.Columns; 
        int totalRows = shapeData.Rows;

        float stepX = finalCellSize.x + spacingOffset;
        float stepY = finalCellSize.y + spacingOffset;

        float totalShapeWidth = (totalColumns * finalCellSize.x) + ((totalColumns - 1) * spacingOffset);
        float totalShapeHeight = (totalRows * finalCellSize.y) + ((totalRows - 1) * spacingOffset);
        parentRect.sizeDelta = new Vector2(totalShapeWidth, totalShapeHeight);

        float pivotOffsetX = finalCellSize.x * 0.5f;
        float pivotOffsetY = finalCellSize.y * 0.5f;

        for (int r = 0; r < totalRows; r++)
        {
            for (int c = 0; c < totalColumns; c++)
            {
                if (shapeData.GetCellState(c, r)) 
                {
                    GameObject spawnedUI = Instantiate(uiPrefab, transform);
                    spawnedUI.name = $"UI_Block_R{r}_C{c}";

                    RectTransform childRect = spawnedUI.GetComponent<RectTransform>();
                    if (childRect != null)
                    {
                        childRect.anchorMin = new Vector2(0f, 1f);
                        childRect.anchorMax = new Vector2(0f, 1f);
                        childRect.pivot = new Vector2(0.5f, 0.5f);
                        childRect.sizeDelta = finalCellSize;

                        float posX = (c * stepX) + pivotOffsetX;
                        float posY = (-r * stepY) - pivotOffsetY;
                        childRect.anchoredPosition = new Vector2(posX, posY);
                    }
                }
            }
        }
    }

    public void ClearGeneratedObjects()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Destroy(transform.GetChild(i).gameObject);
        }
    }
}