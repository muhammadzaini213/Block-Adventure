using UnityEngine;

public enum ColorOption
{
    Blue,
    Green,
    Mint,
    Orange,
    Yellow,
    Pink,
    Purple
}

[System.Serializable]
public class BonusColorEnum
{
    public ColorOption colorOption;
    public Sprite color;
}