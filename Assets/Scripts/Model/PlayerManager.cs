using System.Collections.Generic;

public class PlayerManager
{
    private PlayerDTO player;

    private ExperienceConfig expsystem;
    public string Nickname => player.name;
    public List<PlayerAchievement> achievements => player.achievements;
    public PlayerExperience experience => expsystem.GetPlayerLevel(player.XPAccumulated);
    public int XPToNextLevel => expsystem.xpToNextLevel[experience.level - 1];

    public List<CustomPlayerParam> playerParams => player.playerStats;

    public List<MatchReport> history => player.matchHistory;

    public PlayerManager(PlayerDTO playerData, ExperienceConfig config)
    {
        this.player = playerData ?? new PlayerDTO();
        this.expsystem = config;
    }
}
