using UnityEngine;

namespace Assets.Scripts.CharacterMovementSystem
{
    [RequireComponent(typeof(Rigidbody))]
    public class CharacterMover : MonoBehaviour
    {
        [SerializeField] private float _moveSpeed;
        [SerializeField] private float _rotateSpeed;

        [SerializeField] private float _speed;

        private Rigidbody _rigidBody;

        public Vector2 MoveInput { get; set; }
        public float RotateInput { get; set; }

        private void Start()
        {
            _rigidBody = GetComponent<Rigidbody>();
        }

        private void FixedUpdate()
        {
            var input = new Vector3(MoveInput.x, 0, MoveInput.y);

            _speed = _moveSpeed;

            if (input.z < 0 || Mathf.Abs(input.z) < Mathf.Abs(input.y))
            {
                _speed *= .5f;
            }

            _rigidBody.velocity = transform.TransformDirection(input * _speed);

            _rigidBody.rotation *= Quaternion.Euler(0, RotateInput * _rotateSpeed, 0);
        }
    }
}