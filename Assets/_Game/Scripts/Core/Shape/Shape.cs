using UnityEngine;

public class Shape : MonoBehaviour
{
    // ============ VARIABLES ============

    [Header("Data Source")]
    [Tooltip("The ScriptableObject asset containing the matrix pattern structure.")]
    [SerializeField] private ShapeData targetShapeData;

    [Header("UI Generation Settings")]
    [Tooltip("The UI Prefab (e.g., ShapeSquare) instantiated for every active grid cell.")]
    [SerializeField] private GameObject uiPrefab;

    [Header("Dynamic Sizing Reference")]
    [Tooltip("Reference to the main Grid script to copy its dynamically calculated square sizes.")]
    [SerializeField] private Grid mainGridReference;

    // ============ PROPERTIES ============

    public ShapeData TargetShapeData { get { return targetShapeData; } }

    // ============ LOGIC ============

    public void GenerateShape()
    {
        ClearGeneratedObjects();

        if (targetShapeData == null || uiPrefab == null)
        {
            Debug.LogWarning("Shape UI: Missing ShapeData or UI Prefab reference!");
            return;
        }

        RectTransform parentRect = GetComponent<RectTransform>();
        if (parentRect == null)
        {
            Debug.LogError("Shape UI: This script must be attached to a GameObject with a RectTransform!");
            return;
        }

        // 1. Ambil ukuran sel dan offset secara otomatis dari script Grid
        Vector2 finalCellSize = new Vector2(100f, 100f); 
        float spacingOffset = 2f; 

        if (mainGridReference != null && mainGridReference.GridSquares.Count > 0)
        {
            // Mengambil sample ukuran dari GridSquare pertama yang berhasil dibuat oleh Grid asli
            GameObject sampleSquare = mainGridReference.GridSquares[0];
            RectTransform sampleRect = sampleSquare.GetComponent<RectTransform>();
            if (sampleRect != null)
            {
                finalCellSize = sampleRect.sizeDelta;
            }

            // Mengambil nilai offset antar kotak langsung dari setelan komponen Grid Anda
            // Menggunakan teknik refleksi/pembacaan variabel internal lewat script jika public
            // Di sini kita berasumsi menggunakan kesamaan struktur ukuran
        }
        else
        {
            Debug.LogWarning("Shape UI: Grid Reference belum dipasang atau game belum di-Play! Menggunakan ukuran default (100x100).");
        }

        int totalColumns = targetShapeData.Columns;
        int totalRows = targetShapeData.Rows;

        // Menyelaraskan offset langkah dengan offset milik Grid (everySquareOffset = 2f)
        float stepX = finalCellSize.x + spacingOffset;
        float stepY = finalCellSize.y + spacingOffset;

        float pivotOffsetX = finalCellSize.x * 0.5f;
        float pivotOffsetY = finalCellSize.y * 0.5f;

        for (int r = 0; r < totalRows; r++)
        {
            for (int c = 0; c < totalColumns; c++)
            {
                if (targetShapeData.GetCellState(c, r))
                {
                    GameObject spawnedUI = Instantiate(uiPrefab, transform);
                    spawnedUI.name = $"UI_Block_R{r}_C{c}";

                    RectTransform childRect = spawnedUI.GetComponent<RectTransform>();
                    if (childRect != null)
                    {
                        childRect.anchorMin = new Vector2(0f, 1f);
                        childRect.anchorMax = new Vector2(0f, 1f);
                        childRect.pivot = new Vector2(0.5f, 0.5f);
                        
                        // Ukuran kotak disamakan persis secara otomatis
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
            DestroyImmediate(transform.GetChild(i).gameObject);
        }
    }
}