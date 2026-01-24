using System;
using System.Collections.Generic;
using Unity.Profiling;

[Serializable]
public class PlayerDTO
{
    
    public string name;
    public List<MatchReport> matchHistory;

    public List<PlayerAchievement> achievements;

    public List<CustomPlayerParam> playerStats;
    public long XPAccumulated;
}
