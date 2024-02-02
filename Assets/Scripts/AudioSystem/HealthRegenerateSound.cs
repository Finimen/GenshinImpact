using Assets.Scripts.DamageableSystem;
using UnityEngine;

namespace Assets.Scripts.AudioSystem
{
    public class HealthRegenerateSound : MonoBehaviour
    {
        [SerializeField] private HealthRegenerator _healthRegenerator;

        [SerializeField] private AudioSource _audioSource;

        [SerializeField] private AudioClip[] _audioClips;

        private void Start()
        {
            _healthRegenerator.OnRegenerationCompleted += PlaySound;
        }

        private void PlaySound()
        {
            _audioSource.clip = _audioClips[Random.Range(0, _audioClips.Length)];
            _audioSource.Play();
        }
    }
}