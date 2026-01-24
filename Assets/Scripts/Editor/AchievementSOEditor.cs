using UnityEditor;
using UnityEngine;
[CustomEditor(typeof(Achievement), true)]
public class AchievementSOEditor : Editor
{
    private Achievement item { get { return (target as Achievement); } }
    public override void OnInspectorGUI()
    {
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("GUID:");
        EditorGUILayout.SelectableLabel(item.Id.ToString(), EditorStyles.miniTextField);
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("Name:");
        if (item.AchievementName != item.name)
            item.AchievementName = item.name;
        EditorGUILayout.SelectableLabel(item.AchievementName.ToString(), EditorStyles.miniTextField);
        EditorGUILayout.EndHorizontal();


        EditorGUI.BeginChangeCheck();
        var newIcon = 
            (Sprite)EditorGUILayout.ObjectField("Icon:", item.icon, typeof(Sprite), false);

        if (EditorGUI.EndChangeCheck())
        {
            Undo.RecordObject(item, "Change Icon");
            item.icon = newIcon;
            EditorUtility.SetDirty(item);
        }

    }
    public override Texture2D RenderStaticPreview(string assetPath, UnityEngine.Object[] subAssets, int width, int height)
    {
        Texture2D tex = new Texture2D(item.icon.texture.width, item.icon.texture.height);
        EditorUtility.CopySerialized(item.icon.texture, tex);
        return tex;
    }
}

