using Zenject;
using UnityEngine;
using Assets.Scripts.ImprovementSystem;

namespace Assets.Scripts.ZenjectInstallers
{
    public class ImprovementPanelInstaller : MonoInstaller
    {
        [SerializeField] private ImprovementPanel _main;

        public override void InstallBindings()
        {
            Container
                .Bind<ImprovementPanel>()
                .FromInstance(_main)
                .AsSingle()
                .NonLazy();
        }
    }
}