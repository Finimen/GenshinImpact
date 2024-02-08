using Assets.Scripts.UI;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.ZenjectInstallers
{
    public class CurrentTasksCanvasInstaller : MonoInstaller
    {
        [SerializeField] private CurrentTasksCanvas _main;

        public override void InstallBindings()
        {
            Container
                .Bind<CurrentTasksCanvas>()
                .FromInstance(_main)
                .AsSingle()
                .NonLazy();
        }
    }
}