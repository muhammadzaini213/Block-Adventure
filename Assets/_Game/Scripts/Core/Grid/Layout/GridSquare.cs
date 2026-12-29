using UnityEngine;
using UnityEngine.UI;

public class GridSquare : MonoBehaviour
{
    // ============ VARIABLES ============

    [Header("Visual Components")]
    [Tooltip("The Image component on this square that displays the active sprite layout.")]
    [SerializeField] private Image normalImage;

    [Header("Sprite States")]
    [Tooltip("The default texture sprite used when this grid cell slot is empty.")]
    [SerializeField] private Sprite emptyBackgroundSprite;

    [Tooltip("The preview texture sprite used when a shape is hovering over this slot.")]
    [SerializeField] private Sprite hoverSprite;
    private Sprite occupiedBlockSprite;
    private Color emptyColor = Color.white;
    public int currentBonusColorIndex;

    // ============ PUBLIC PROPERTIES ============

    public Image NormalImage => normalImage;
    public bool IsOccupied { get; private set; }

    // ============ LOGIC ============

    public void SetImage(bool setFirstImage)
    {
        if (normalImage == null)
        {
            Debug.LogError($"GridSquare: Missing Image reference on {gameObject.name}!", this);
            return;
        }

        if (emptyBackgroundSprite != null)
        {
            normalImage.sprite = emptyBackgroundSprite;
        }

        emptyColor = setFirstImage ? Color.white : new Color(0.9f, 0.9f, 0.9f, 1f);
        normalImage.color = emptyColor;
    }

    public void SetSquareSize(Vector2 size, float scale)
    {
        RectTransform rectTransform = GetComponent<RectTransform>();

        if (rectTransform != null)
        {
            rectTransform.sizeDelta = size;
            rectTransform.localScale = new Vector3(scale, scale, scale);
        }
    }

    public void UpdateHoverState(Color validHoverColor, Color conflictColor)
    {
        if (normalImage == null) return;

        if (IsOccupied)
        {
            normalImage.color = conflictColor;

            if (hoverSprite != null)
            {
                normalImage.sprite = hoverSprite;
            }

            return;
        }

        normalImage.color = validHoverColor;

        if (hoverSprite != null)
        {
            normalImage.sprite = hoverSprite;
        }
    }

    public void RevertHoverState()
    {
        if (normalImage == null) return;

        if (IsOccupied)
        {
            normalImage.color = Color.white;
            if (occupiedBlockSprite != null)
            {
                normalImage.sprite = occupiedBlockSprite;
            }
            return;
        }

        normalImage.color = emptyColor;
        if (emptyBackgroundSprite != null)
        {
            normalImage.sprite = emptyBackgroundSprite;
        }
    }
    public void PlaceShapeBlock(Sprite blockSprite, int bonusColorIndex)
    {
        IsOccupied = true;
        occupiedBlockSprite = blockSprite;
        currentBonusColorIndex = bonusColorIndex;

        if (normalImage != null)
        {
            normalImage.color = Color.white;
            if (occupiedBlockSprite != null)
            {
                normalImage.sprite = occupiedBlockSprite;
            }
        }

        Debug.Log($"[GridSquare] [{gameObject.name}] Sprite updated to occupied texture asset.");
    }

    public void ClearOccupiedState()
    {
        IsOccupied = false;

        if (normalImage != null)
        {
            normalImage.color = emptyColor;
            if (emptyBackgroundSprite != null)
            {
                normalImage.sprite = emptyBackgroundSprite;
            }
        }
    }

    // ============ PUBLIC API ============
    public int CurrentBonusColorIndex => currentBonusColorIndex;
}