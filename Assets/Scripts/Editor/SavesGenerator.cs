
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

#if UNITY_EDITOR
using UnityEditor;
[CustomEditor(typeof(SavesGenerator))]
public class SavesGeneratorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        if (GUILayout.Button("Save"))
        {
            var gen = (target as SavesGenerator);
            var dtoAchievements = gen
                .achievements
                .Select<AchievemenetSavesGeneratorDTO, PlayerAchievement>(a => a)
                .ToList();
            System.IO.File.WriteAllText(
                System.IO.Path.Combine(Application.persistentDataPath, "save.json"),
                JsonUtility.ToJson(new PlayerDTO
                {
                    name = gen.pname,
                    achievements = dtoAchievements,
                    matchHistory = gen.matchHistory,
                    playerStats = gen.playerStats,
                    XPAccumulated = gen.XPAccumulated
                }));
        }
    }
}
#endif

[CreateAssetMenu(fileName = "SavesGenerator", menuName = "Scriptable Objects/SavesGenerator")]
public class SavesGenerator : ScriptableObject
{
    [SerializeField]
    public string pname;
    [Space]
    [SerializeField]
    public List<MatchReport> matchHistory;
    [Space]
    [SerializeField]
    public List<CustomPlayerParam> playerStats;
    [Space]
    [SerializeField]
    public List<AchievemenetSavesGeneratorDTO> achievements;
    [Space]
    [SerializeField]
    public long XPAccumulated;

    
}
