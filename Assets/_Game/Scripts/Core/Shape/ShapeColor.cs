using UnityEngine;
using UnityEngine.UI;

public class ShapeColor : MonoBehaviour
{
    public ColorOption colorOption { get; private set; }

    public void SetColorOption(ColorOption newColorOption)
    {
        colorOption = newColorOption;
    }

    public void UpdateShapeColor(Sprite newColor)
    {
        Image[] shapeImages = GetComponentsInChildren<Image>();
        if (shapeImages == null || shapeImages.Length == 0)
        {
            Debug.LogWarning($"ShapeColor: No Image components to update color on {gameObject.name}!", this);
            return;
        }

        foreach (Image img in shapeImages)
        {
            img.sprite = newColor;
        }
    }
}