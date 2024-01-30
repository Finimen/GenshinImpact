using Assets.Scripts.AudioSystem;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.ZenjectInstallers
{
    public class BackgroundMusicPlayerInstaller : MonoInstaller
    {
        [SerializeField] private BackgroundMusicPlayer _main;

        public override void InstallBindings()
        {
            Container
                .Bind<BackgroundMusicPlayer>()
                .FromInstance(_main)
                .AsSingle()
                .NonLazy();
        }
    }
}