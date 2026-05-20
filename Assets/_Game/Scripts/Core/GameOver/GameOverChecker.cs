using System.Collections.Generic;
using UnityEngine;

public class GameOverChecker : MonoBehaviour
{
    // ============ VARIABLES ============

    [Header("Dependencies")]
    [Tooltip("The GameOverHandler component responsible for displaying the game over screen.")]
    [SerializeField] private GameOverHandler gameOverHandler;

    private Grid                grid;
    private BlockOptionManager  blockOptionManager;
    private GameOverDetector    detector;

    // ============ UNITY EVENTS ============

    void Awake()
    {
        grid               = Object.FindFirstObjectByType<Grid>();
        blockOptionManager = Object.FindFirstObjectByType<BlockOptionManager>();
        detector           = new GameOverDetector();

        if (grid == null)
        {
            Debug.LogWarning("GameOverChecker: Grid not found in scene.");
        }

        if (blockOptionManager == null)
        {
            Debug.LogWarning("GameOverChecker: BlockOptionManager not found in scene.");
        }

        if (gameOverHandler == null)
        {
            Debug.LogWarning("GameOverChecker: GameOverHandler reference is missing. Assign it in the Inspector.");
        }
    }

    // ============ PUBLIC API ============

    public void RunGameOverCheck()
    {
        if (grid == null || blockOptionManager == null) return;

        List<ShapeData> availableShapes = blockOptionManager.GetAvailableShapes();

        // Tidak ada shape aktif berarti semua slot kosong, belum saatnya cek game over.
        if (availableShapes.Count == 0) return;

        bool isGameOver = detector.HasAnyValidPlacementForAll(grid, availableShapes);

        if (isGameOver)
        {
            Debug.Log("[GameOverChecker] No valid placements remaining. Triggering game over.");
            gameOverHandler?.TriggerGameOver();
        }
    }
}