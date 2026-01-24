using System;
using UnityEngine;
using Zenject;
using static UnityEngine.Rendering.DebugUI;

public class CustomStatsPresenter : IInitializable, IDisposable
{
    private PlayerManager _manager;
    private SignalBus _bus;
    public CustomStatsPresenter(PlayerManager manager, SignalBus bus)
    {
        _manager = manager;
        _bus = bus;
        _bus.Subscribe<CustomStatsSignal>(SetData);
    }

    private void SetData(CustomStatsSignal viewSignal)
    {
        var view = viewSignal.View;
        foreach (var m in _manager.playerParams)
            view.AddCustomParam(m.name, m.shortDescription, m.pts);
    }

    public void Initialize()
    {
    }

    public void Dispose()
    {
        _bus.Unsubscribe<CustomStatsSignal>(SetData);
    }
}
