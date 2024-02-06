using UnityEngine;
using Zenject;

namespace Assets.Scripts.ZenjectInstallers
{
    internal class GameStateChangerInstaller : MonoInstaller
    {
        [SerializeField] private GameStateChanger _main;

        public override void InstallBindings()
        {
            Container
                .Bind<GameStateChanger>()
                .FromInstance(_main)
                .AsSingle()
                .NonLazy();
        }
    }
}