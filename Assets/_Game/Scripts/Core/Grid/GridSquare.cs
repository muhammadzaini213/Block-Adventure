using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GridSquare : MonoBehaviour
{
    // ============ VARIABLES ============

    [Header("Visual Components")]
    [Tooltip("The Image component on this square that displays the background sprite.")]
    [SerializeField] private Image normalImage;

    [Tooltip("List of sprites used for alternating square patterns (e.g., Index 0 for light, Index 1 for dark).")]
    [SerializeField] private List<Sprite> normalSprites;

    // ============ PUBLIC PROPERTIES ============

    public Image NormalImage => normalImage;
    public IReadOnlyList<Sprite> NormalSprites => normalSprites;

    // ============ UNITY EVENTS ============

    void Start()
    {
    }

    // ============ LOGIC ============

    public void SetImage(bool setFirstImage)
    {
        if (normalImage == null)
        {
            Debug.LogError($"GridSquare: Missing Image reference on {gameObject.name}!", this);
            return;
        }

        if (normalSprites == null || normalSprites.Count < 2)
        {
            Debug.LogError($"GridSquare: Please assign at least 2 sprites to the Normal Sprites list on {gameObject.name}!", this);
            return;
        }

        normalImage.sprite = setFirstImage ? normalSprites[0] : normalSprites[1];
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
}