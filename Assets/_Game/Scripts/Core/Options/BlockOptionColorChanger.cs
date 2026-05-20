using UnityEngine;
using UnityEngine.UI;

public class BlockOptionColorChanger : MonoBehaviour
{
    private ShapeColor[] shapeColors;

    public void ChangeShapeColors(Sprite color)
    {
        shapeColors = GetComponentsInChildren<ShapeColor>();
        if (shapeColors == null || shapeColors.Length == 0)
        {
            Debug.LogWarning($"BlockOptionColorChanger: No ShapeColor components assigned in {gameObject.name}!", this);
            return;
        }

        foreach (ShapeColor shapeColor in shapeColors)
        {
            shapeColor.UpdateShapeColor(color);
        }
    }
}
