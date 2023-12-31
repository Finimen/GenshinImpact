using UnityEngine;
using Zenject;

namespace Assets.Scripts.ZenjectInstallers
{
    public class CameraInstaller : MonoInstaller
    {
        [SerializeField] private Camera _main;

        public override void InstallBindings()
        {
            Container
                .Bind<Camera>()
                .FromInstance(_main)
                .AsSingle()
                .NonLazy();
        }
    }
}