using UnityEngine;

namespace Assets.Scripts.CameraSystem
{
    public class ImprovementPlayerCamera : MonoBehaviour
    {
        [SerializeField] private float _lerpSpeed = 1.0f;

        [SerializeField] private float _moveSpeed = 10;

        [SerializeField] private Transform _ui;

        private MainInput _input;

        private Vector3 _targetPoint;

        private void OnEnable()
        {
            _input = new MainInput();
            _input.Enable();

            _targetPoint = _ui.position;
        }

        private void OnDisable()
        {
            _input.Disable();
        }

        private void Update()
        {
            var moveInput = _input.Gameplay.Movement.ReadValue<Vector2>() * _moveSpeed;

            _targetPoint += new Vector3(moveInput.x, moveInput.y);

            _ui.position = Vector3.Lerp(_ui.position, _targetPoint, _lerpSpeed * Time.deltaTime);
        }
    }
}