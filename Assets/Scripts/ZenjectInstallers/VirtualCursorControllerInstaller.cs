using Assets.Scripts.Environment;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.ZenjectInstallers
{
    public class VirtualCursorControllerInstaller : MonoInstaller
    {
        [SerializeField] private VirtualCursorController _main;

        public override void InstallBindings()
        {
            Container
                .Bind<VirtualCursorController>()
                .FromInstance(_main)
                .AsSingle()
                .NonLazy();
        }
    }
}