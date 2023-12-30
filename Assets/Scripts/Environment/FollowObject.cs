using UnityEngine;

namespace Assets.Scripts.Environment
{
    public class FollowObject : MonoBehaviour
    {
        [SerializeField] private Transform _target;

        [SerializeField] private Vector3 _offset;

        [SerializeField] private float _moveSpeed = 1;
        [SerializeField] private float _rotateSpeed = 1;

        private void Update()
        {
            transform.position = Vector3.Lerp(transform.position, GetTargetPoint(), _moveSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Lerp(transform.rotation, _target.rotation, _rotateSpeed * Time.deltaTime);
        }

        private Vector3 GetTargetPoint()
        {
            return _target.position + _target.TransformDirection(_offset);
        }

        [ContextMenu("ResetOffset")]
        private void ResetOffset()
        {
            transform.position = GetTargetPoint();
            transform.rotation = _target.rotation;
        }
    }
}