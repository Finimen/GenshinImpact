using Assets.Scripts.ImprovementSystem;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.ZenjectInstallers
{
    public class CurrentImprovementPanelInstaller : MonoInstaller
    {
        [SerializeField] private CurrentImprovementPanel _main;

        public override void InstallBindings()
        {
            Container
                .Bind<CurrentImprovementPanel>()
                .FromInstance(_main)
                .AsSingle()
                .NonLazy();
        }
    }
}