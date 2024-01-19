using Assets.Scripts.Settings;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.ZenjectInstallers
{
    public class CombatRaycastSettingsInstaller : MonoInstaller
    {
        [SerializeField] private RaycastSettings _main;

        public override void InstallBindings()
        {
            Container
                .Bind<RaycastSettings>()
                .FromInstance(_main)
                .AsSingle()
                .NonLazy();
        }
    }
}