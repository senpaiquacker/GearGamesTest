using System;
using System.Collections.Generic;
using Zenject;

public class ToggleMenuPresenter : IInitializable, IDisposable
{
    private readonly MenuTabHandler windowsHandler;
    private readonly TabPrefabConfigSO TabsConfig;
    private readonly IToggleBuilder builder;
    private readonly UIPrefabsLib lib;
    private readonly SignalBus _bus;
    private readonly DiContainer _container;
    private Dictionary<TabPrefab, ToggleElement> toggles;

    public ToggleMenuPresenter(
        DiContainer container,
        SignalBus bus,
        MenuTabHandler handler,
        TabPrefabConfigSO config,
        IToggleBuilder builder,
        UIPrefabsLib lib)
    {
        _container = container;
        this.windowsHandler = handler;
        this.TabsConfig = config;
        this.builder = builder;
        this.lib = lib;
        _bus = bus;
        _bus.Subscribe<ToggleMenuSignal>(StartCompound);
    }
    

    private void StartCompound(ToggleMenuSignal signal)
    {
        toggles = builder.Build(signal.View, lib.togglePrefabStyle.GetComponent<ToggleElement>(), TabsConfig.Prefabs);
        foreach (var v in toggles)
        {
            v.Value.selected += () => windowsHandler.Show(v.Key, (t) => _container.InstantiatePrefab(t));
        }
    }

    public void Dispose()
    {
        _bus.Unsubscribe<ToggleMenuSignal>(StartCompound);
        foreach (var tab in toggles)
        {
            tab.Value.selected -= () => windowsHandler.Show(tab.Key, (t) => _container.InstantiatePrefab(t));
        }
    }

    public void Initialize()
    {
    }
}
