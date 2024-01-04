using Zenject;
using UnityEngine;
using Assets.Scripts.Settings;

namespace Assets.Scripts.ZenjectInstallers
{
    public class SceneParentsSettingsInstaller : MonoInstaller
    {
        [SerializeField] private SceneParentsSettings _main;

        public override void InstallBindings()
        {
            Container
                .Bind<SceneParentsSettings>()
                .FromInstance(_main)
                .AsSingle()
                .NonLazy();
        }
    }
}