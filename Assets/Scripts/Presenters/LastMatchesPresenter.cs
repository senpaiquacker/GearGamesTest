using System;
using System.Linq;
using UnityEngine;
using Zenject;

public class LastMatchesPresenter : IInitializable, IDisposable
{

    private PlayerManager _manager;
    private SignalBus _bus;
    private IconToMatchStatusSO table;
    public LastMatchesPresenter(PlayerManager manager, SignalBus bus, [Inject] IconToMatchStatusSO table)
    {
        _manager = manager;
        _bus = bus;
        this.table = table;
        _bus.Subscribe<LastMatchSignal>(SetData);
    }

    private void SetData(LastMatchSignal viewSignal)
    {
        var view = viewSignal.View;
        foreach(var m in _manager.history)
            view.AddLastMatch(table.table[m.result], m.matchmaking.ToString(), m.mode.ToString());
    }
    public void Initialize() { }

    public void Dispose()
    {
        _bus.Unsubscribe<LastMatchSignal>(SetData);
    }
}
