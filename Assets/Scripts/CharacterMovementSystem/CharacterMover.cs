using UnityEngine;

namespace Assets.Scripts.CharacterMovementSystem
{
    [RequireComponent(typeof(Rigidbody))]
    public class CharacterMover : MonoBehaviour
    {
        [SerializeField] private float _walkSpeed = 5;
        [SerializeField] private float _runSpeed = 10;
        
        [Space(25)]
        [SerializeField] private float _rotateSpeed;

        [Space(25)]
        [SerializeField, Range(.5f, 1)] private float _lateralSpeedMultiplier = .75f;

        private Rigidbody _rigidBody;

        public Vector2 MoveInput { get; set; }
        public float RotateInput { get; set; }
        public bool RunningInput { get; set; }

        private void Start()
        {
            _rigidBody = GetComponent<Rigidbody>();
        }

        private void OnDisable()
        {
            _rigidBody.velocity = Vector3.zero;
        }

        private void FixedUpdate()
        {
            var input = new Vector3(MoveInput.x, 0, MoveInput.y);

            var currentSpeed = _walkSpeed;

            if (input.z < 0 || Mathf.Abs(input.z) < Mathf.Abs(input.y))
            {
                currentSpeed *= _lateralSpeedMultiplier;
            }
            else if (RunningInput)
            {
                currentSpeed = _runSpeed;
            }

            _rigidBody.velocity = transform.TransformDirection(input * currentSpeed);

            _rigidBody.rotation *= Quaternion.Euler(0, RotateInput * _rotateSpeed, 0);
        }
    }
}