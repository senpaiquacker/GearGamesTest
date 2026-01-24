using System;

using UnityEngine;



[CreateAssetMenu(fileName = "NewAchievement", menuName = "Game/Player Achievement")]
public class Achievement : ScriptableObject
{
    [SerializeField]
    private string id = RegenerateId();

    public Guid Id => new(id);

    public Sprite icon;
    public string AchievementName;

    public static string RegenerateId() => Guid.NewGuid().ToString();
    public static void RegenerateId(Achievement achievement) => achievement.id = Guid.NewGuid().ToString();
}
