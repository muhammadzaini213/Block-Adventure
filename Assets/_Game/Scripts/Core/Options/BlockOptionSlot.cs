using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class BlockOptionSlot : MonoBehaviour
{
    // ============ VARIABLES ============

    [Header("Container Settings")]
    [Tooltip("The Shape component currently held inside this options container slot.")]
    [SerializeField] private Shape containedShape;

    // ============ UNITY EVENTS ============

    private void Start()
    {
        if (containedShape != null)
        {
            Invoke(nameof(AlignShapeToCenter), 0.04f);
        }
    }

    // ============ LOGIC ============

    public void SpawnShape(Shape shapePrefab)
    {
        if (shapePrefab == null)
        {
            Debug.LogError("Shape Prefab yang dimasukkan kosong (null)!");
            return;
        }

        if (containedShape != null)
        {
            Destroy(containedShape.gameObject);
        }

        containedShape = Instantiate(shapePrefab, transform);
        AlignShapeToCenter();
    }

    public void AlignShapeToCenter()
    {
        if (containedShape == null)
        {
            containedShape = GetComponentInChildren<Shape>();
        }

        if (containedShape != null)
        {
            RectTransform shapeRect = containedShape.GetComponent<RectTransform>();
            if (shapeRect != null)
            {
                shapeRect.anchorMin = new Vector2(0.5f, 0.5f);
                shapeRect.anchorMax = new Vector2(0.5f, 0.5f);
                shapeRect.pivot = new Vector2(0.5f, 0.5f);
                
                shapeRect.anchoredPosition = Vector2.zero;
                shapeRect.localScale = Vector3.one;
            }

            containedShape.GenerateShape();
        }
    }
}