using UnityEngine;

namespace Assets.Scripts.CameraSystem
{
    [RequireComponent(typeof(Camera))]
    public class PlayerCamera : MonoBehaviour
    {
        [SerializeField] private Transform _target;

        [Space(25)]
        [SerializeField] private Vector3 _positionOffset;
        [SerializeField] private Vector3 _rotationOffset;

        [Space(25)]
        [SerializeField] private float _moveSpeed;
        [SerializeField] private float _rotateSpeed;

        private void Update()
        {
            var targetPosition = _target.position + _target.TransformDirection(_positionOffset);
            var targetRotation = _target.rotation * Quaternion.Euler(_rotationOffset);

            transform.position =  Vector3.Lerp(transform.position, targetPosition, _moveSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, _rotateSpeed * Time.deltaTime);
        }
    }
}