using Zenject;
using SubscribeNetworkMessageService;

public class ZenjectInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.BindInterfacesAndSelfTo<SubscribeService>().AsSingle().NonLazy();
    }
}
