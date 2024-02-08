using Assets.Scripts.TaskSystem;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.ZenjectInstallers
{
    public class TaskControllerInstaller : MonoInstaller
    {
        [SerializeField] private TaskController _template;

        public override void InstallBindings()
        {
            Container
                .Bind<TaskController>()
                .FromInstance(_template)
                .AsSingle()
                .NonLazy();
        }
    }
}