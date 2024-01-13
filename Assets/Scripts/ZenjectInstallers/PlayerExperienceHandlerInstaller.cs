using Assets.Scripts.ExperienceSystem;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.ZenjectInstallers
{
    public class PlayerExperienceHandlerInstaller : MonoInstaller
    {
        [SerializeField] private PlayerExperienceHandler _handler;

        public override void InstallBindings()
        {
            Container
                .Bind<PlayerExperienceHandler>()
                .FromInstance(_handler)
                .AsSingle()
                .NonLazy();
        }
    }
}