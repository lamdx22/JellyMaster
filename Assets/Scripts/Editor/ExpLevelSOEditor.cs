using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(ArrayIntSO))]
public class ExpLevelSOEditor : Editor
{
    public override void OnInspectorGUI()
    {
        ArrayIntSO arrayIntSO = (ArrayIntSO)target;

        serializedObject.Update();

        SerializedProperty arrayProperty = serializedObject.FindProperty("Arrays");

        for (int i = 0; i < arrayProperty.arraySize; i++)
        {
            SerializedProperty element = arrayProperty.GetArrayElementAtIndex(i);
            EditorGUILayout.PropertyField(element, new GUIContent($"Level {i + 1}"));
        }

        if (GUILayout.Button("Add New Level"))
        {
            arrayProperty.arraySize++;
        }

        serializedObject.ApplyModifiedProperties();
    }
}
