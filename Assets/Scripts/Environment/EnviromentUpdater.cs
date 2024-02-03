using Assets.Scripts.LocationSystem;
using DG.Tweening;
using UnityEngine;

namespace Assets.Scripts.Environment
{
    public class EnvironmentUpdater : MonoBehaviour
    {
        [SerializeField] private Locator _locator;

        [SerializeField] private float _duration = 1f;

        private void Start()
        {
            _locator.OnNewLocation += UpdateFog;
        }

        private void UpdateFog()
        {
            DOTween.To(() => RenderSettings.fogDensity, x => RenderSettings.fogDensity = x, _locator.CurrentLocation.FogDensity, _duration);
            DOTween.To(() => RenderSettings.fogColor, x => RenderSettings.fogColor = x, _locator.CurrentLocation.FogColor, _duration);
        }
    }
}