using Assets.Scripts.ImprovementSystem;
using Zenject;
using UnityEngine;

namespace Assets.Scripts.ZenjectInstallers
{
    public class PlayerImprovementChangerInstaller : MonoInstaller
    {
        [SerializeField] private PlayerImprovementChanger _main;

        public override void InstallBindings()
        {
            Container
                .Bind<PlayerImprovementChanger>()
                .FromInstance(_main)
                .AsSingle()
                .NonLazy();
        }
    }
}