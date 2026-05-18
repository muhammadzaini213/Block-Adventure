using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(Shape))]
public class ShapeEditor : Editor
{
    // ============ UNITY EVENTS ============

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        Shape shapeComponent = (Shape)target;

        EditorGUILayout.Space(15);
        
        // ============ ACTIONS ============
        EditorGUILayout.BeginHorizontal();
        
        if (GUILayout.Button("Generate UI Shape", GUILayout.Height(30)))
        {
            Undo.RegisterCompleteObjectUndo(shapeComponent.gameObject, "Generate UI Shape Layout");
            shapeComponent.GenerateShape();
            EditorUtility.SetDirty(shapeComponent.gameObject);
        }

        if (GUILayout.Button("Clear UI Shape", GUILayout.Height(30)))
        {
            Undo.RegisterCompleteObjectUndo(shapeComponent.gameObject, "Clear UI Shape Layout");
            shapeComponent.ClearGeneratedObjects();
            EditorUtility.SetDirty(shapeComponent.gameObject);
        }

        EditorGUILayout.EndHorizontal();
    }
}