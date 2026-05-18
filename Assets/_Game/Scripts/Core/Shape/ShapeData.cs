using UnityEngine;

// ============ SCRIPTABLE OBJECT CREATION ============
[CreateAssetMenu(fileName = "NewShapeData", menuName = "Level Design/Shape Data", order = 1)]
public class ShapeData : ScriptableObject
{
    // ============ VARIABLES ============

    [Header("Board Dimensions")]
    [Tooltip("The number of horizontal columns in the shape grid.")]
    [SerializeField] private int columns = 3;

    [Tooltip("The number of vertical rows in the shape grid.")]
    [SerializeField] private int rows = 3;

    [Header("Grid Data")]
    [Tooltip("Flattened array representing the grid states. True means the cell is active/filled.")]
    [SerializeField] private bool[] gridStates = new bool[6];

    // ============ PROPERTIES ============

    public int Columns { get { return columns; } }
    public int Rows { get { return rows; } }
    public bool[] GridStates { get { return gridStates; } }

    // ============ LOGIC ============

    public void ClearBoard()
    {
        gridStates = new bool[columns * rows];
    }

    public bool GetCellState(int column, int row)
    {
        int index = row * columns + column;
        if (index >= 0 && index < gridStates.Length)
        {
            return gridStates[index];
        }
        return false;
    }

    public void SetCellState(int column, int row, bool state)
    {
        int index = row * columns + column;
        if (index >= 0 && index < gridStates.Length)
        {
            gridStates[index] = state;
        }
    }
}