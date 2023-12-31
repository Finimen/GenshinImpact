using Assets.Scripts.Settings;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.ZenjectInstallers
{
    public class CombatRaycastSettingsInstaller : MonoInstaller
    {
        [SerializeField] private CombatRaycastSettings _main;

        public override void InstallBindings()
        {
            Container
                .Bind<CombatRaycastSettings>()
                .FromInstance(_main)
                .AsSingle()
                .NonLazy();
        }
    }
}