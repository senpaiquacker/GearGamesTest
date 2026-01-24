using UnityEngine;

public class AchievementDataSignal
{
    public AchievementsGrid View { get; private set; }

    public AchievementDataSignal(AchievementsGrid view)
    {
        View = view;
    }
}
