using TMPro;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
[CustomEditor(typeof(TextStyleProvider))]
public class TextStyleProviderEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        var script = (TextStyleProvider)target;

        if (GUILayout.Button("Retrieve Default Sheet", GUILayout.Height(25)))
        {
            script.defaultStyle = TMP_Settings.defaultStyleSheet;
        }

    }
}

#endif


[CreateAssetMenu(fileName = "Text Style Provider", menuName = "TextMeshPro/Style Provider")]
public class TextStyleProvider : ScriptableObject
{
    [SerializeField]
    public TMP_StyleSheet defaultStyle;
    public TMP_FontAsset defaultFont;
    
    public string defaultFontStyleName;
    [Space]

    public TMP_FontAsset headerFont;
    public string headerFontStyleName;
    [Space]

    public TMP_FontAsset clickedFont;
    public string clickedFontStyleName;

    [Space]
    public TMP_FontAsset defaultButtonFont;
    public string defaultButtonInactiveFontName;
    public string defaultButtonActiveFontName;

    private void Awake()
    {
        
    }
}
