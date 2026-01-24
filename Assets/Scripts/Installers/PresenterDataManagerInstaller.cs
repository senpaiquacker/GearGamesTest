using System.Runtime.CompilerServices;
using UnityEngine;
using Zenject;

[CreateAssetMenu(fileName = "NewPlayerDataPresenterInstaller", menuName = "Zenject/Existing Project Installers/PresenterDataManagerInstaller")]
public class PresenterDataManagerInstaller : ScriptableObjectInstaller<PresenterDataManagerInstaller>
{
    [SerializeField]
    private IconToMatchStatusSO iconConfig;
    [SerializeField]
    private AchievementsSO achievementsTable;
    public override void InstallBindings()
    {
        
        Container.DeclareSignal<PlayerProfileSignal>();
        Container.DeclareSignal<LastMatchSignal>();
        Container.DeclareSignal<CustomStatsSignal>();
        Container.DeclareSignal<AchievementDataSignal>();

        Container.BindInstance(iconConfig);
        Container.BindInstance(achievementsTable);

        Container.Bind<LastMatchesPresenter>()
            .AsSingle()
            .NonLazy();
        Container.Bind<XPDataPresenter>()
            .AsSingle()
            .NonLazy();
        Container.Bind<CustomStatsPresenter>()
            .AsSingle()
            .NonLazy();
        Container.Bind<AchievementsGridPresenter>()
            .AsSingle()
            .NonLazy();

    }
}
