using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class AchievementsGrid : MonoBehaviour
{
    [Inject] private SignalBus _bus;

    [SerializeField]
    private int ElementsInRow = 3;

    [SerializeField]
    private AchievementDataPreview previewPrefab;
    [SerializeField]
    private GameObject rowPrefab;

    private List<AchievementDataPreview> currentAchievements = new List<AchievementDataPreview>();

    private Transform lastRow;
    private void Awake()
    {
        _bus.Fire(new AchievementDataSignal(this));
    }
    public void AddAchievement(Sprite icon, string name, string date)
    {
        if (currentAchievements.Count % 3 == 0)
            lastRow = Instantiate(rowPrefab, transform).transform;
        var newEl = Instantiate(previewPrefab, lastRow);

        newEl.IconImage = icon;
        newEl.AchievementName = name;
        newEl.DateAchieved = date;
        currentAchievements.Add(newEl);

    }
}
