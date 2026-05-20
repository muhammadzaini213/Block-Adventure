using UnityEngine;

[CreateAssetMenu(fileName = "NewShapeData", menuName = "Bonus/Color", order = 1)]
public class BonusColorData : ScriptableObject
{
    public BonusColorEnum[] bonusColorEnums;
}