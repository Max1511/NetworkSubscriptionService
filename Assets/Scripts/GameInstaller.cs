using Zenject;

public class GameInstaller : MonoInstaller
{

    /// <summary>
    /// Регистрируем сервис и тестовый обработчик
    /// </summary>
    public override void InstallBindings()
    {
        Container.BindInterfacesAndSelfTo<CustomNetworkService>()
            .AsSingle()
            .NonLazy();

        Container.BindInterfacesTo<ClientTestHandler>()
            .AsSingle()
            .NonLazy();
    }
}