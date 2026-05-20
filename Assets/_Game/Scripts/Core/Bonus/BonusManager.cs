using UnityEngine;

public class BonusManager : MonoBehaviour
{
    public static BonusManager Instance { get; private set; }

    [SerializeField] private BonusColorData bonusColorData;
    private BlockOptionColorChanger blockOptionColorChanger;
    private int currentColorIndex = 0;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("BonusManager: Multiple instances detected! Destroying duplicate.", this);
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        blockOptionColorChanger = FindObjectOfType<BlockOptionColorChanger>();
        if (bonusColorData == null)
        {
            Debug.LogWarning("BonusManager: BonusColorData is not assigned!", this);
        }
    }

    private void Update()
    {
        ApplyBonusColor();
    }


    public void ApplyBonusColor()
    {
        if (blockOptionColorChanger == null || bonusColorData == null) return;
        BonusColorEnum currentColorEnum = bonusColorData.bonusColorEnums[currentColorIndex];
        blockOptionColorChanger.ChangeShapeColors(currentColorEnum.color);
    }

    public void CycleBonusColor()
    {
        int random = Random.Range(0, bonusColorData.bonusColorEnums.Length);
        currentColorIndex = random;
        ApplyBonusColor();
    }
}