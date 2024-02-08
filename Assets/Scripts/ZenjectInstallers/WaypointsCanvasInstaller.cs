using Assets.Scripts.UI;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.ZenjectInstallers
{
    public class WaypointsCanvasInstaller : MonoInstaller
    {
        [SerializeField] private WaypointsCanvas _main;

        public override void InstallBindings()
        {
            Container
                .Bind<WaypointsCanvas>()
                .FromInstance(_main)
                .AsSingle()
                .NonLazy();
        }
    }
}