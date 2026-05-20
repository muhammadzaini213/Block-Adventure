using System.Collections.Generic;
using UnityEngine;

public class BlockOptionManager : MonoBehaviour
{
    // ============ VARIABLES ============

    [Header("Pool Options")]
    [Tooltip("The library of unique visual shape data structures that can be chosen to fill the slots.")]
    [SerializeField] private ShapeData[] blockOptions;

    [Header("Spawner Settings")]
    [Tooltip("The base UI Shape Prefab template containing the Shape script layout system.")]
    [SerializeField] private GameObject shapePrefab;

    private BlockOptionSlot[] blockOptionSlots;

    // ============ UNITY EVENTS ============

    private void Awake()
    {
        blockOptionSlots = GetComponentsInChildren<BlockOptionSlot>();
    }

    private void Start()
    {
        InitializeSlots();
    }

    // ============ LOGIC ============

    public void InitializeSlots()
    {
        if (blockOptionSlots == null || blockOptionSlots.Length == 0)
        {
            Debug.Log($"[BlockOptionManager] [{gameObject.name}] No BlockOptionSlot components found in child layout elements!");
            return;
        }

        foreach (BlockOptionSlot slot in blockOptionSlots)
        {
            if (slot != null)
            {
                SpawnRandomShapeInSlot(slot);
            }
        }
    }

    public void OnShapePlacedSuccessfully(BlockOptionSlot emptySlot)
    {
        if (emptySlot == null) return;

        SpawnRandomShapeInSlot(emptySlot);
        Debug.Log($"[BlockOptionManager] [{gameObject.name}] Slot {emptySlot.name} was cleared! Spawned a new replacement block layout.");
    }

    private void SpawnRandomShapeInSlot(BlockOptionSlot slot)
    {
        if (shapePrefab == null)
        {
            Debug.LogError($"[BlockOptionManager] [{gameObject.name}] Cannot spawn shape because ShapePrefab is missing!");
            return;
        }

        if (blockOptions == null || blockOptions.Length == 0)
        {
            Debug.LogError($"[BlockOptionManager] [{gameObject.name}] No ShapeData available inside the blockOptions array configuration.");
            return;
        }

        Shape shapeComp = shapePrefab.GetComponent<Shape>();
        if (shapeComp == null)
        {
            Debug.LogError($"[BlockOptionManager] [{gameObject.name}] Assigned ShapePrefab does not contain a Shape.cs component script attached.");
            return;
        }

        ShapeData chosenData = blockOptions[Random.Range(0, blockOptions.Length)];
        shapeComp.CurrentShapeData = chosenData;

        slot.SpawnShape(shapeComp);
    }

    public List<ShapeData> GetAvailableShapes()
    {
        List<ShapeData> available = new List<ShapeData>();

        foreach (BlockOptionSlot slot in blockOptionSlots)
        {
            // Slot dianggap aktif jika masih punya child shape di dalamnya.
            if (slot != null && slot.transform.childCount > 0)
            {
                Shape shapeComp = slot.GetComponentInChildren<Shape>();
                if (shapeComp != null && shapeComp.CurrentShapeData != null)
                {
                    available.Add(shapeComp.CurrentShapeData);
                }
            }
        }

        return available;
    }
}