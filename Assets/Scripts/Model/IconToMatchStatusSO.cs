using System.Collections.Generic;
using System;
using UnityEngine;
using System.Linq;

[CreateAssetMenu(fileName = "New Match Status Lookup Table", menuName = "UI/MatchStatusIconsLookUp")]
public class IconToMatchStatusSO : ScriptableObject
{
    [SerializeField]
    private List<IconToStatus> pairs = new List<IconToStatus>(Enum.GetValues(typeof(MatchResult)).Length);

    public Dictionary<MatchResult, Sprite> table => pairs.ToDictionary(a => a.result, a => a.Icon);

#if UNITY_EDITOR
    private void OnValidate()
    {
        var statusCount = Enum.GetValues(typeof(MatchResult)).Length;
        if (pairs.Count > statusCount)
            pairs.RemoveRange(3, pairs.Count - statusCount);
        else if (pairs.Count < statusCount)
            pairs.AddRange(new List<IconToStatus>(statusCount - pairs.Count));
        for (int i = 0; i < pairs.Count; i++)
            pairs[i].result = (MatchResult)i;
    }
#endif
}

[Serializable]
public class IconToStatus
{

    public MatchResult result;
    public Sprite Icon;
}
