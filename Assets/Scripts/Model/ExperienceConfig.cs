using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New XP Table", menuName = "Game/Experience Config")]
public class ExperienceConfig : ScriptableObject
{
    public List<int> xpToNextLevel = new List<int>();
    public IEnumerable<int> GetXpToLevel()
    {
        var sum = 0;
        foreach (var xp in xpToNextLevel)
        {
            sum += xp;
            yield return sum;
        }
    }
    public PlayerExperience GetPlayerLevel(decimal overall)
    {
        var pxp = new PlayerExperience();
        foreach (decimal xp in GetXpToLevel())
        {
            if (overall < xp)
            {
                pxp.XP = (int)(xp - overall);
                return pxp;
            }

            pxp.level++;
        }
        pxp.XP = xpToNextLevel[xpToNextLevel.Count - 1];
        return pxp;
    }
}
