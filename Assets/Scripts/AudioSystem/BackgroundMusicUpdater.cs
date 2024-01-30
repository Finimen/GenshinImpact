using Assets.Scripts.LocationSystem;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.AudioSystem
{
    public class BackgroundMusicUpdater : MonoBehaviour
    {
        [SerializeField] private Locator _locator;

        [Inject] private BackgroundMusicPlayer _player;

        private void Start()
        {
            _locator.OnNewLocation += UpdateClip;
        }

        private void UpdateClip()
        {
            _player.SetAudioClip(_locator.CurrentLocation.Clip);
        }
    }
}