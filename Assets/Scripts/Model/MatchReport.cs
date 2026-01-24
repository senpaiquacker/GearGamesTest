using System;

[Serializable]
public class MatchReport
{
    public Guid matchId;
    public MatchResult result;
    public MatchMakingMode matchmaking;
    public GameMode mode;
    public DateTime date;
}

public enum MatchResult
{
    Victory,
    Defeat,
    Draw
}

public enum MatchMakingMode
{
    Ranked,
    Unranked,
}
public enum GameMode
{
    Battle,
    Skirmish,
    KingOfTheHill
}
