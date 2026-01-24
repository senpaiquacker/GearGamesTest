using UnityEngine;
using Zenject;

[CreateAssetMenu(
    fileName = "NewPlayerManagerInstaller",
    menuName = "Zenject/Existing Project Installers/PlayerSavesInstaller"
)]
public class PlayerSavesInstaller : ScriptableObjectInstaller<PlayerSavesInstaller>
{
    public override void InstallBindings()
    {
        Container
            .Bind<IPlayerDataProvider>()
            .To<SaveLoadManager>()
            .AsSingle();
    }
}
