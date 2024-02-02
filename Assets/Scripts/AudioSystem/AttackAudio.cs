using Assets.Scripts.CombatSystem;
using UnityEngine;

namespace Assets.Scripts.AudioSystem
{
    public class AttackAudio : MonoBehaviour
    {
        [SerializeField] private BaseAttackController _attackController;

        [SerializeField] private AudioSource _audioSource;

        [SerializeField] private AudioClip[] _audioClips;

        private void Start()
        {
            _attackController.OnUsed += PlaySound;
        }

        private void PlaySound()
        {
            _audioSource.clip = _audioClips[Random.Range(0, _audioClips.Length)];
            _audioSource.Play();
        }
    }
}