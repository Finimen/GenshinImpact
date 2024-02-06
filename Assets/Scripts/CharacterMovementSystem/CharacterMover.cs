using Assets.Scripts.Settings;
using Assets.Scripts.UnitSystem;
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
        
        [Space(25)]        
        [SerializeField] protected float _staminaRunPrice = .01f;

        [Space(25)]
        [SerializeField] private RaycastSettings _groundCheck;

        private IStaminaHandler _staminaHandler;

        private Rigidbody _rigidBody;

        private float _multiplierSpeed = 1;

        public Vector2 MoveInput { get; set; }
        public float RotateInput { get; set; }
        public bool RunningInput { get; set; }

        public void SetMultiplierSpeed(float multiplier)
        {
            _multiplierSpeed = multiplier;
        }

        private void Move()
        {
            var input = new Vector3(MoveInput.x, 0, MoveInput.y);

            var currentSpeed = _walkSpeed * _multiplierSpeed;

            if (input.z < 0 || Mathf.Abs(input.z) < Mathf.Abs(input.y))
            {
                currentSpeed *= _lateralSpeedMultiplier;
            }
            else if (RunningInput && _staminaHandler.Stamina >= _staminaRunPrice)
            {
                currentSpeed = _runSpeed * _multiplierSpeed;

                _staminaHandler.DecreaseStamina(_staminaRunPrice);
            }

            _rigidBody.velocity = transform.TransformDirection(input * currentSpeed);
        }

        private void Start()
        {
            _rigidBody = GetComponent<Rigidbody>();

            _staminaHandler = GetComponent<IStaminaHandler>();
        }

        private void OnDisable()
        {
            _rigidBody.velocity = Vector3.zero;
        }

        private void FixedUpdate()
        {
            var rayCastCenter = Physics.Raycast(transform.position + Vector3.up, -Vector3.up, _groundCheck.Distance, _groundCheck.LayerMask, _groundCheck.TriggerInteraction);
            var rayCastLeft = Physics.Raycast(transform.position + Vector3.up + transform.TransformDirection(Vector3.right * .15f), -Vector3.up, _groundCheck.Distance, _groundCheck.LayerMask, _groundCheck.TriggerInteraction);
            var rayCastRight = Physics.Raycast(transform.position + Vector3.up + transform.TransformDirection(Vector3.left * .15f), -Vector3.up, _groundCheck.Distance, _groundCheck.LayerMask, _groundCheck.TriggerInteraction);
            var rayCastForward = Physics.Raycast(transform.position + Vector3.up + transform.TransformDirection(Vector3.forward * .15f), -Vector3.up, _groundCheck.Distance, _groundCheck.LayerMask, _groundCheck.TriggerInteraction);
            var rayCastBack = Physics.Raycast(transform.position + Vector3.up + transform.TransformDirection(Vector3.back * .15f), -Vector3.up, _groundCheck.Distance, _groundCheck.LayerMask, _groundCheck.TriggerInteraction);

            if (rayCastCenter || rayCastLeft || rayCastRight || rayCastForward || rayCastBack)
            {
                Move();
            }

            _rigidBody.rotation *= Quaternion.Euler(0, RotateInput * _rotateSpeed, 0);
        }
    }
}