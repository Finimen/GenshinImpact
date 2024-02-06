using Assets.Scripts.Settings;
using DG.Tweening;
using UnityEngine;

namespace Assets.Scripts.CameraSystem
{
    public class GameplayPlayerCamera : MonoBehaviour
    {
        [SerializeField] private Transform _target;

        [Space(25)]
        [SerializeField] private Vector3 _positionOffset;
        [SerializeField] private Vector3 _rotationOffset;

        [Space(25)]
        [SerializeField] private float _moveSpeed;
        [SerializeField] private float _rotateSpeed;

        [Space(25)]
        [SerializeField] private RaycastSettings _settings;

        [SerializeField] private Transform _camera;

        [Space(25)]
        [SerializeField] private float _offsetMultiplier = 1;

        private Vector3 _currentOffset;

        private float _duration = 1;

        public void SetOffsetMultiplier(float offsetMultiplier)
        {
            DOTween.To(() => _offsetMultiplier, x => _offsetMultiplier = x, offsetMultiplier, _duration);
        }

        private void RayCast()
        {
            if (Physics.Raycast(_camera.transform.position, (_camera.transform.position - _target.position).normalized, out var hit, Vector3.Distance(_target.position, _camera.position),
                _settings.LayerMask, _settings.TriggerInteraction) && hit.collider.transform != _target)
            {
                _currentOffset.z = Mathf.Clamp(_currentOffset.z * 0.95f, _positionOffset.z / 4, _positionOffset.z);
            }
            else
            {
                _currentOffset.z = Mathf.Clamp(_currentOffset.z * 1.05f, _positionOffset.z / 4, _positionOffset.z);
            }
        }

        private void Start()
        {
            _currentOffset = _positionOffset;
        }

        private void Update()
        {
            var positionOffset = new Vector3(_currentOffset.x * _offsetMultiplier, _currentOffset.y, _currentOffset.z * _offsetMultiplier);
            
            var targetPosition = _target.position + _target.TransformDirection(positionOffset);
            var targetRotation = _target.rotation * Quaternion.Euler(_rotationOffset);

            transform.position = Vector3.Lerp(transform.position, targetPosition, _moveSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, _rotateSpeed * Time.deltaTime);
        }
    }
}