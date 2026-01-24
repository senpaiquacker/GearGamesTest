using System;
using UnityEngine.Video;
using Zenject;

public class XPDataPresenter : IInitializable, IDisposable
{
    private PlayerManager _manager;
    private SignalBus _bus;
    public XPDataPresenter(PlayerManager manager, SignalBus bus)
    {
        _manager = manager;
        _bus = bus;
        _bus.Subscribe<PlayerProfileSignal>(SetData);
    }

    private void SetData(PlayerProfileSignal viewSignal)
    {
        var view = viewSignal.View;
        view.XPView.Current = _manager.experience.XP;
        view.XPView.Required = _manager.XPToNextLevel;
        view.Level = _manager.experience.level;
        view.NickName = _manager.Nickname;
    }

    public void Initialize()
    {
    }

    public void Dispose()
    {
        _bus.Unsubscribe<PlayerProfileSignal>(SetData);
    }
}
