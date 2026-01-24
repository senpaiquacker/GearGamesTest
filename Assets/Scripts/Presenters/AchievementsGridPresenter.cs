using System;
using System.Linq;
using UnityEngine;
using Zenject;

public class AchievementsGridPresenter : IInitializable, IDisposable
{
    private PlayerManager _manager;
    private SignalBus _bus;
    private AchievementsSO lookUpTable;


    public AchievementsGridPresenter(PlayerManager manager, SignalBus bus, [Inject] AchievementsSO table)
    {
        _manager = manager;
        _bus = bus;
        lookUpTable = table;
        _bus.Subscribe<AchievementDataSignal>(SetData);
    }
    private void SetData(AchievementDataSignal signal)
    {
        var view = signal.View;
        foreach(var m in _manager.achievements)
        {
            var guids = lookUpTable.achievements.Select(a => a.Id).ToList();
            var achievement = lookUpTable.achievements.First(a => a.Id == m.achievementGuid);

            view.AddAchievement(achievement.icon, achievement.name, m.acquired ? ((DateTime)m.date).ToString("dd/MM/yy") : "");
        }
    }
    public void Initialize() { }

    public void Dispose()
    {

    }
}
