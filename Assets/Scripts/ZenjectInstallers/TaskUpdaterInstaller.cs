using Assets.Scripts.TaskSystem;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.ZenjectInstallers
{
    public class TaskUpdaterInstaller : MonoInstaller
    {
        [SerializeField] private TaskUpdater _main;

        public override void InstallBindings()
        {
            Container
                .Bind<TaskUpdater>()
                .FromInstance(_main)
                .AsSingle()
                .NonLazy();
        }
    }
}