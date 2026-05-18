using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(ShapeData))]
public class ShapeDataEditor : Editor
{
    // ============ UNITY EVENTS ============

    public override void OnInspectorGUI()
    {
        ShapeData shapeScript = (ShapeData)target;

        serializedObject.Update();

        SerializedProperty columnsProp = serializedObject.FindProperty("columns");
        SerializedProperty rowsProp = serializedObject.FindProperty("rows");
        SerializedProperty gridStatesProp = serializedObject.FindProperty("gridStates");

        DrawClearBoardButton(shapeScript, columnsProp.intValue, rowsProp.intValue);
        
        DrawDimensionFields(columnsProp, rowsProp, gridStatesProp, shapeScript);

        DrawGridMatrix(columnsProp.intValue, rowsProp.intValue, gridStatesProp);

        if (GUI.changed)
        {
            serializedObject.ApplyModifiedProperties();
            EditorUtility.SetDirty(shapeScript);
        }
    }

    // ============ LOGIC ============

    private void DrawClearBoardButton(ShapeData shapeScript, int columns, int rows)
    {
        if (GUILayout.Button("Clear Board", GUILayout.Height(25)))
        {
            Undo.RecordObject(shapeScript, "Clear Shape Board");
            shapeScript.ClearBoard();
        }
        EditorGUILayout.Space(5);
    }

    private void DrawDimensionFields(SerializedProperty columnsProp, SerializedProperty rowsProp, SerializedProperty gridStatesProp, ShapeData shapeScript)
    {
        EditorGUI.BeginChangeCheck();
        
        EditorGUILayout.PropertyField(columnsProp);
        EditorGUILayout.PropertyField(rowsProp);

        if (columnsProp.intValue < 1) columnsProp.intValue = 1;
        if (rowsProp.intValue < 1) rowsProp.intValue = 1;

        if (EditorGUI.EndChangeCheck() || gridStatesProp.arraySize != columnsProp.intValue * rowsProp.intValue)
        {
            int targetSize = columnsProp.intValue * rowsProp.intValue;
            if (gridStatesProp.arraySize != targetSize)
            {
                Undo.RecordObject(shapeScript, "Resize Grid Dimensions");
                
                bool[] newMatrix = new bool[targetSize];
                int oldColumns = columnsProp.intValue; 
                int oldRows = gridStatesProp.arraySize / Mathf.Max(1, oldColumns);
                
                for (int r = 0; r < rowsProp.intValue; r++)
                {
                    for (int c = 0; c < columnsProp.intValue; c++)
                    {
                        if (r < oldRows && c < oldColumns)
                        {
                            int oldIndex = r * oldColumns + c;
                            int newIndex = r * columnsProp.intValue + c;
                            if (oldIndex < gridStatesProp.arraySize)
                            {
                                newMatrix[newIndex] = gridStatesProp.GetArrayElementAtIndex(oldIndex).boolValue;
                            }
                        }
                    }
                }

                gridStatesProp.ClearArray();
                gridStatesProp.arraySize = targetSize;
                for (int i = 0; i < targetSize; i++)
                {
                    gridStatesProp.GetArrayElementAtIndex(i).boolValue = newMatrix[i];
                }
            }
        }
        EditorGUILayout.Space(10);
    }

    private void DrawGridMatrix(int columns, int rows, SerializedProperty gridStatesProp)
    {
        if (gridStatesProp.arraySize != columns * rows) return;

        float cellSize = 25f;
        
        for (int r = 0; r < rows; r++)
        {
            EditorGUILayout.BeginHorizontal();
            for (int c = 0; c < columns; c++)
            {
                int index = r * columns + c;
                SerializedProperty cellProp = gridStatesProp.GetArrayElementAtIndex(index);

                Color originalColor = GUI.backgroundColor;
                GUI.backgroundColor = cellProp.boolValue ? Color.white : new Color(0.8f, 0.3f, 0.3f); // red

                if (GUILayout.Button("", GUILayout.Width(cellSize), GUILayout.Height(cellSize)))
                {
                    cellProp.boolValue = !cellProp.boolValue;
                }

                GUI.backgroundColor = originalColor;
            }
            EditorGUILayout.EndHorizontal();
        }
    }
}