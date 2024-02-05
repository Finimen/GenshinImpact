using Assets.Scripts.DialogSystem;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.ZenjectInstallers
{
    public class DialogCanvasInstaller : MonoInstaller
    {
        [SerializeField] private DialogCanvas _main;

        public override void InstallBindings()
        {
            Container
                .Bind<DialogCanvas>()
                .FromInstance(_main)
                .AsSingle()
                .NonLazy();
        }
    }
}