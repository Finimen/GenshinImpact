using Assets.Scripts.UnitSystem;
using UnityEngine;

namespace Assets.Scripts.AudioSystem
{
    public class StaminaEmptyAudio : MonoBehaviour
    {
        [SerializeField] private Unit _unit;

        [SerializeField] private AudioSource _audioSource;

        [SerializeField] private float _minStamina = 10;

        [SerializeField] private AudioClip[] _audioClips;

        private void Start()
        {
            _unit.OnStaminaDecreased += PlaySound;
        }

        private void PlaySound(float value)
        {
            if (_unit.Stamina <= _minStamina)
            {
                _audioSource.clip = _audioClips[Random.Range(0, _audioClips.Length)];
                _audioSource.Play();
            }
        }
    }
}