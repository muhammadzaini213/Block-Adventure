using UnityEngine;

public class GridColor : MonoBehaviour
{
    public ColorOption colorOption { get; private set; }

    public void SetColorOption(ColorOption newColorOption)
    {
        colorOption = newColorOption;
    }
}