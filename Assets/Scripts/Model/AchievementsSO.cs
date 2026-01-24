using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewAchievementCodex", menuName = "Game/Achievement Codex")]
public class AchievementsSO : ScriptableObject
{
    public List<Achievement> achievements;
}
