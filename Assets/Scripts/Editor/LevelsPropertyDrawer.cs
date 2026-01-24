using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(ExperienceConfig))]
public class LevelTableEditor : Editor
{
    SerializedProperty xpThresholds;

    private void OnEnable()
    {
        xpThresholds = serializedObject.FindProperty("xpToNextLevel");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("Level Table", EditorStyles.boldLabel);
        xpThresholds.arraySize += EditorGUILayout.IntField("Size", xpThresholds.arraySize) - xpThresholds.arraySize;
        EditorGUILayout.EndHorizontal();
        for (int i = 0; i < xpThresholds.arraySize; i++)
        {
            string label = $"Level {i + 1}";
            EditorGUILayout.PropertyField(xpThresholds.GetArrayElementAtIndex(i), new GUIContent(label));
        }

        EditorGUILayout.Space();

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Add Level"))
        {
            xpThresholds.arraySize++;
        }
        if (GUILayout.Button("Remove Level"))
        {
            if (xpThresholds.arraySize > 0)
                xpThresholds.arraySize--;
        }
        EditorGUILayout.EndHorizontal();

        serializedObject.ApplyModifiedProperties();
    }
}
