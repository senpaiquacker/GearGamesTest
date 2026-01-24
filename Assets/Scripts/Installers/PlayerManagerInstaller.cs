using UnityEngine;
using Zenject;

[CreateAssetMenu(
    fileName = "NewPlayerManagerInstaller",
    menuName = "Zenject/Existing Project Installers/PlayerManagerInstaller"
)]
public class PlayerManagerInstaller : ScriptableObjectInstaller<PlayerManagerInstaller>
{
    [SerializeField]
    private ExperienceConfig config;
    public override void InstallBindings()
    {
        Container.Bind<PlayerManager>()
            .FromMethod(ctx =>
            {
                var saveLoad = ctx.Container.Resolve<IPlayerDataProvider>();
                return new PlayerManager(saveLoad.Load(), config);
            })
            .AsSingle();
        //.Bind<PlayerManager>()
        //.FromInstance()
        //.AsSingle();
    }
}
