using UnityEngine;

namespace Assets.Scripts.CharacterMovementSystem
{
    [RequireComponent(typeof(CharacterMover))]
    public class PlayerCharacterInput : MonoBehaviour
    {
        [SerializeField] private float _sensitivity = .1f;
        
        private MainInput _input;

        private CharacterMover _mover;

        private void OnEnable()
        {
            _input = new MainInput();
            _input.Enable();
        }

        private void OnDisable()
        {
            _input.Disable();
        }

        private void Start()
        {
            _mover = GetComponent<CharacterMover>();
        }

        private void Update()
        {
            _mover.MoveInput = _input.Gameplay.Movement.ReadValue<Vector2>();

            _mover.RunningInput = _input.Gameplay.Run.IsPressed();

            ReadRotateInput();
        }

        private void ReadRotateInput()
        {
            var delta = _input.Gameplay.MouseHorizontal.ReadValue<float>() * _sensitivity;

            _mover.RotateInput = delta;
        }
    }
}