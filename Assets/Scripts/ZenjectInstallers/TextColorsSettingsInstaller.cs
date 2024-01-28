using Zenject;
using UnityEngine;
using Assets.Scripts.UI;

namespace Assets.Scripts.ZenjectInstallers
{
    public class TextColorsSettingsInstaller : MonoInstaller
    {
        [SerializeField] private TextColorsSettings _settings;

        public override void InstallBindings()
        {
            Container
                .Bind<TextColorsSettings>()
                .FromInstance(_settings)
                .AsSingle()
                .NonLazy();
        }
    }
}