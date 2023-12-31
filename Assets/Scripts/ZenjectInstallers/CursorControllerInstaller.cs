using Assets.Scripts.Environment;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.ZenjectInstallers
{
    public class CursorControllerInstaller : MonoInstaller
    {
        [SerializeField] private CursorController _main;

        public override void InstallBindings()
        {
            Container
                .Bind<CursorController>()
                .FromInstance(_main)
                .AsSingle()
                .NonLazy();
        }
    }
}