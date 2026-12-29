using UnityEngine;
using UnityEngine.UI;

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
    private Sprite shapeColorSprite;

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
        GenerateShape(BonusManager.Instance.currentBonusColorSprite);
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

    public void GenerateShape(Sprite shapeColorSprite)
    {
        this.shapeColorSprite = shapeColorSprite;

        ClearGeneratedObjects();

        if (uiPrefab == null || shapeData == null)
        {
            Debug.LogWarning("Shape: Missing uiPrefab or shapeData configuration!");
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

        int minCol = int.MaxValue;
        int maxCol = int.MinValue;
        int minRow = int.MaxValue;
        int maxRow = int.MinValue;
        bool hasActiveCells = false;

        for (int r = 0; r < shapeData.Rows; r++)
        {
            for (int c = 0; c < shapeData.Columns; c++)
            {
                if (shapeData.GetCellState(c, r))
                {
                    if (c < minCol) minCol = c;
                    if (c > maxCol) maxCol = c;
                    if (r < minRow) minRow = r;
                    if (r > maxRow) maxRow = r;
                    hasActiveCells = true;
                }
            }
        }

        if (!hasActiveCells) return;

        int activeColumns = (maxCol - minCol) + 1;
        int activeRows = (maxRow - minRow) + 1;

        float stepX = finalCellSize.x + spacingOffset;
        float stepY = finalCellSize.y + spacingOffset;

        float totalActiveWidth = (activeColumns * finalCellSize.x) + ((activeColumns - 1) * spacingOffset);
        float totalActiveHeight = (activeRows * finalCellSize.y) + ((activeRows - 1) * spacingOffset);
        parentRect.sizeDelta = new Vector2(totalActiveWidth, totalActiveHeight);

        float centerOffsetX = (minCol + maxCol) * 0.5f * stepX;
        float centerOffsetY = (minRow + maxRow) * 0.5f * stepY;

        for (int r = 0; r < shapeData.Rows; r++)
        {
            for (int c = 0; c < shapeData.Columns; c++)
            {
                if (shapeData.GetCellState(c, r)) 
                {
                    GameObject spawnedUI = Instantiate(uiPrefab, transform);
                    spawnedUI.name = $"UI_Block_R{r}_C{c}";

                    Image blockImage = spawnedUI.GetComponentInChildren<Image>();
                    if (blockImage != null && shapeColorSprite != null)
                    {
                        blockImage.sprite = shapeColorSprite;
                    }

                    RectTransform childRect = spawnedUI.GetComponent<RectTransform>();
                    if (childRect != null)
                    {
                        childRect.anchorMin = new Vector2(0.5f, 0.5f);
                        childRect.anchorMax = new Vector2(0.5f, 0.5f);
                        childRect.pivot = new Vector2(0.5f, 0.5f);
                        childRect.sizeDelta = finalCellSize;

                        float posX = (c * stepX) - centerOffsetX;
                        float posY = -(r * stepY) + centerOffsetY;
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