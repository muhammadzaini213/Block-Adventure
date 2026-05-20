using Unity.VisualScripting;
using UnityEngine;

public class BonusManager : MonoBehaviour
{
    public static BonusManager Instance { get; private set; }

    [SerializeField] private BonusColorData bonusColorData;

    [SerializeField]
    [Range(0, 100)]
    private int bonucChangePercentage = 20;
    private int currentColorIndex = 0;
    public Sprite currentBonusColorSprite { get; private set; }

    private BlockOptionColorChanger blockOptionColorChanger;
    [SerializeField] private BonusPopupUI bonusPopupUI;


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
        CycleBonusColor();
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
        currentBonusColorSprite = bonusColorData.bonusColorEnums[currentColorIndex].color;

        int change = Random.Range(0, 100);

        if (change < bonucChangePercentage)
        {
            int gacha = Random.Range(0, bonusColorData.bonusColorEnums.Length);
            int bonusIndex = gacha;
            bonusPopupUI.gameObject.SetActive(true);
            bonusPopupUI.SetBonusSprite(bonusColorData.bonusColorEnums[bonusIndex].colorOption);
        }

        ApplyBonusColor();
    }
}