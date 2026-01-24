using UnityEngine;
using Zenject;

public class MenuInstaller : MonoInstaller
{
    [SerializeField] private MenuTabPlaceHolder placeholder;
    [SerializeField] private TabPrefabConfigSO tabConfig;
    [SerializeField] private UIPrefabsLib prefabStyles;
    public override void InstallBindings()
    {
        SignalBusInstaller.Install(Container);
        Container.DeclareSignal<ToggleMenuSignal>();

        Debug.Log("Started Install");
        Container.BindInstance(placeholder);
        Container.BindInstance(tabConfig);
        Container.BindInstance(prefabStyles);

        Container.Bind<MenuTabHandler>()
                 .AsSingle()
                 .NonLazy();

        Container.Bind<IToggleBuilder>().To<MenuToggleBuilder>().AsSingle();
        Container.BindInterfacesAndSelfTo<ToggleMenuPresenter>().AsSingle().NonLazy();
    }
}
