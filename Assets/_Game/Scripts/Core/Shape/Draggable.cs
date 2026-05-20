using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(RectTransform))]
public class Draggable : MonoBehaviour, IPointerDownHandler, IDragHandler, IEndDragHandler
{
    // ============ VARIABLES ============

    [Header("UI Drag Settings")]
    [SerializeField]
    [Tooltip("The canvas hosting this UI element. If left blank, the script will automatically find it in the parent hierarchy.")]
    private Canvas targetCanvas;
    private GridCompleteChecker grid;
    private RectTransform rectTransform;
    public bool IsDragging { get; private set; }

    [Header("Audio")]
    [SerializeField] private AudioClip dragSound;
    [SerializeField][Range(0f, 10f)] private float dragVolume = 2f;

    // ============ UNITY EVENTS ============

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        if (targetCanvas == null)
        {
            targetCanvas = GetComponentInParent<Canvas>();
        }

        grid = GameObject.FindGameObjectWithTag("Grid")?.GetComponent<GridCompleteChecker>();
        if (grid == null)
        {
            Debug.LogWarning("Cant find GridCompleteChecker reference for Shape. Make sure there's a GameObject with tag 'Grid' and a GridCompleteChecker component in the scene.");
        }

    }

    // ============ INTERACTIVE UI LOGIC ============

    public void OnPointerDown(PointerEventData eventData)
    {
        IsDragging = true;
        SfxPlayer.Instance.PlayUISfx(dragSound, dragVolume);

        Debug.Log($"[Draggable] [{gameObject.name}] Started being dragged at screen position {eventData.position}");
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (targetCanvas == null) return;

        rectTransform.anchoredPosition += eventData.delta / targetCanvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        IsDragging = false;
        Debug.Log($"[Draggable] [{gameObject.name}] Was dropped at screen position {eventData.position}");
    }
}