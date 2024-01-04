using Assets.Scripts.UnitSystem;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.ZenjectInstallers
{
    public class PlayerUnitInstaller : MonoInstaller
    {
        [SerializeField] private PlayerUnit _player;

        public override void InstallBindings()
        {
            Container
                .Bind<PlayerUnit>()
                .FromInstance(_player)
                .AsSingle()
                .NonLazy();
        }
    }
}