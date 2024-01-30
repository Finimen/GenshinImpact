using Assets.Scripts.UnitSystem;
using UnityEngine;

namespace Assets.Scripts.AudioSystem
{
    public class UnitMovementSounds : MonoBehaviour
    {
        [SerializeField] private Unit _unit;
        
        [Space(25)]
        [SerializeField] private float _walkSpeed = .01f;
        [SerializeField] private float _runSpeed = .01f;

        [Space(25)]
        [SerializeField] private AudioSource _footstepSource;

        [SerializeField] private float _minPitch = 1;
        [SerializeField] private float _maxPitch = 1;

        [Space(25)]
        [SerializeField] private AudioClip[] _walkClips;
        [SerializeField] private AudioClip[] _runClips;

        private void Update()
        {
            if (_unit.MovingSpeed > _runSpeed && !_footstepSource.isPlaying)
            {
                _footstepSource.clip = _runClips[Random.Range(0, _runClips.Length)];
                _footstepSource.pitch = Random.Range(_minPitch, _maxPitch);
                
                _footstepSource.Play();
            }
            else if (_unit.MovingSpeed > _walkSpeed && !_footstepSource.isPlaying)
            {
                _footstepSource.clip = _walkClips[Random.Range(0, _walkClips.Length)];
                _footstepSource.pitch = Random.Range(_minPitch, _maxPitch);
                
                _footstepSource.Play();
            }
        }
    }
}