using System;
using UnityEngine;

[Serializable]
public class AchievemenetSavesGeneratorDTO
{
    
    public Achievement achievement;

    public bool acquired;

    [SerializeField] private string dateString;

    public DateTime? Date
    {
        get => string.IsNullOrEmpty(dateString) ? (DateTime?)null : DateTime.Parse(dateString);
        set => dateString = value?.ToString("O"); // ISO 8601
    }

    public static implicit operator PlayerAchievement(AchievemenetSavesGeneratorDTO dto)
        => new PlayerAchievement
        {
            achievementGuid = dto.achievement.Id,
            acquired = dto.acquired,
            date = dto.acquired ? dto.Date.Value : new JsonDateTime()
        };
}
